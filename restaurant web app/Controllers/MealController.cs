using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using restaurant_web_app.Filters;
using restaurant_web_app.Models;
using restaurant_web_app.Repository;
using restaurant_web_app.ViewModels;

namespace restaurant_web_app.Controllers;

[AdminOnly]
public class MealController : Controller
{
    private readonly IMealRepository _mealRepository;
    private readonly IWebHostEnvironment _environment;

    public MealController(IMealRepository mealRepository, IWebHostEnvironment environment)
    {
        _mealRepository = mealRepository;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _mealRepository.GetCategoriesWithMealsAsync();
        return View(categories);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new MealFormVM();
        await FillLists(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MealFormVM vm)
    {
        if (!ModelState.IsValid)
        {
            await FillLists(vm);
            return View(vm);
        }

        var meal = new Meal
        {
            Name = vm.Name,
            Description = vm.Description,
            Price = vm.Price,
            IsActive = vm.IsActive
        };

        if (vm.ImageFile is { Length: > 0 })
        {
            meal.ImageUrl = await SaveMealImage(vm.ImageFile);
        }

        foreach (var categoryId in vm.SelectedCategoryIds.Distinct())
        {
            meal.MealCategoryMeals.Add(new Menu
            {
                MealCategoryId = categoryId
            });
        }

        foreach (var ingredient in vm.Ingredients.Where(x => x.IsSelected && x.Quantity is > 0))
        {
            meal.MealIngredients.Add(new MealIngredient
            {
                IngredientId = ingredient.IngredientId,
                Quantity = ingredient.Quantity!.Value
            });
        }

        await _mealRepository.AddMealAsync(meal);
        await _mealRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var meal = await _mealRepository.GetMealForEditAsync(id);

        if (meal is null)
        {
            return NotFound();
        }

        var vm = new MealFormVM
        {
            Id = meal.Id,
            Name = meal.Name,
            Description = meal.Description,
            Price = meal.Price,
            IsActive = meal.IsActive,
            ExistingImageUrl = meal.ImageUrl,
            SelectedCategoryIds = meal.MealCategoryMeals.Select(x => x.MealCategoryId).ToList(),
            Ingredients = meal.MealIngredients
                .Select(x => new MealIngredientInputVM
                {
                    IngredientId = x.IngredientId,
                    IsSelected = true,
                    Quantity = x.Quantity
                })
                .ToList()
        };

        await FillLists(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MealFormVM vm)
    {
        if (id != vm.Id)
        {
            return NotFound();
        }

        var meal = await _mealRepository.GetMealForEditAsync(id);

        if (meal is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            vm.ExistingImageUrl = meal.ImageUrl;
            await FillLists(vm);
            return View(vm);
        }

        meal.Name = vm.Name;
        meal.Description = vm.Description;
        meal.Price = vm.Price;
        meal.IsActive = vm.IsActive;

        if (vm.RemoveImage)
        {
            meal.ImageUrl = null;
        }

        if (vm.ImageFile is { Length: > 0 })
        {
            meal.ImageUrl = await SaveMealImage(vm.ImageFile);
        }

        UpdateCategories(meal, vm.SelectedCategoryIds);
        UpdateIngredients(meal, vm.Ingredients);

        await _mealRepository.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        return await SetActiveState(id, true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        return await SetActiveState(id, false);
    }

    private async Task FillLists(MealFormVM vm)
    {
        var categories = await _mealRepository.GetCategoriesAsync();
        vm.Categories = categories
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = vm.SelectedCategoryIds.Contains(c.Id)
            })
            .ToList();

        var selectedIngredients = vm.Ingredients.ToDictionary(x => x.IngredientId);
        var ingredients = await _mealRepository.GetIngredientsWithUnitsAsync();

        vm.Ingredients = ingredients
            .Select(i => new MealIngredientInputVM
            {
                IngredientId = i.Id,
                IngredientName = i.Name,
                UnitName = i.Unit!.Name,
                IsSelected = selectedIngredients.ContainsKey(i.Id) && selectedIngredients[i.Id].IsSelected,
                Quantity = selectedIngredients.ContainsKey(i.Id) ? selectedIngredients[i.Id].Quantity : null
            })
            .ToList();
    }

    private void UpdateCategories(Meal meal, IEnumerable<int> selectedIds)
    {
        var selectedCategoryIds = selectedIds.Distinct().ToHashSet();
        var categoryLinksToRemove = meal.MealCategoryMeals
            .Where(x => !selectedCategoryIds.Contains(x.MealCategoryId))
            .ToList();
        var existingCategoryIds = meal.MealCategoryMeals
            .Select(x => x.MealCategoryId)
            .ToHashSet();

        _mealRepository.RemoveMenuLinks(categoryLinksToRemove);

        foreach (var categoryId in selectedCategoryIds.Where(x => !existingCategoryIds.Contains(x)))
        {
            meal.MealCategoryMeals.Add(new Menu
            {
                MealId = meal.Id,
                MealCategoryId = categoryId
            });
        }
    }

    private void UpdateIngredients(Meal meal, IEnumerable<MealIngredientInputVM> ingredientInputs)
    {
        var selectedIngredients = ingredientInputs
            .Where(x => x.IsSelected && x.Quantity is > 0)
            .GroupBy(x => x.IngredientId)
            .ToDictionary(x => x.Key, x => x.First().Quantity!.Value);
        var selectedIngredientIds = selectedIngredients.Keys.ToHashSet();
        var ingredientLinksToRemove = meal.MealIngredients
            .Where(x => !selectedIngredientIds.Contains(x.IngredientId))
            .ToList();
        var existingIngredientIds = meal.MealIngredients
            .Select(x => x.IngredientId)
            .ToHashSet();

        _mealRepository.RemoveMealIngredientLinks(ingredientLinksToRemove);

        foreach (var mealIngredient in meal.MealIngredients.Where(x => selectedIngredientIds.Contains(x.IngredientId)))
        {
            mealIngredient.Quantity = selectedIngredients[mealIngredient.IngredientId];
        }

        foreach (var ingredient in selectedIngredients.Where(x => !existingIngredientIds.Contains(x.Key)))
        {
            meal.MealIngredients.Add(new MealIngredient
            {
                MealId = meal.Id,
                IngredientId = ingredient.Key,
                Quantity = ingredient.Value
            });
        }
    }

    private async Task<IActionResult> SetActiveState(int id, bool isActive)
    {
        var meal = await _mealRepository.FindMealAsync(id);

        if (meal is null)
        {
            return NotFound();
        }

        meal.IsActive = isActive;
        await _mealRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveMealImage(IFormFile imageFile)
    {
        var uploadsPath = Path.Combine(_environment.WebRootPath, "upload", "meals");
        Directory.CreateDirectory(uploadsPath);

        var extension = Path.GetExtension(imageFile.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsPath, fileName);

        await using var stream = System.IO.File.Create(filePath);
        await imageFile.CopyToAsync(stream);

        return $"/upload/meals/{fileName}";
    }
}
