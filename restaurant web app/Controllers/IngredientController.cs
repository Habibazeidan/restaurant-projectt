using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using restaurant_web_app.Filters;
using restaurant_web_app.Models;
using restaurant_web_app.Repository;
using restaurant_web_app.ViewModels;

namespace restaurant_web_app.Controllers;

[AdminOnly]
public class IngredientController : Controller
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IWebHostEnvironment _environment;

    public IngredientController(
        IIngredientRepository ingredientRepository,
        IWebHostEnvironment environment)
    {
        _ingredientRepository = ingredientRepository;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        var ingredients = await _ingredientRepository.GetAllWithUnitsAsync();
        return View(ingredients);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new IngredientFormVM();
        await FillUnits(vm);

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IngredientFormVM vm)
    {
        if (!ModelState.IsValid)
        {
            await FillUnits(vm);
            return View(vm);
        }

        var ingredient = new Ingredient
        {
            Name = vm.Name,
            CurrentQuantity = vm.CurrentQuantity,
            UnitId = vm.UnitId,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        try
        {
            if (vm.ImageFile is { Length: > 0 })
            {
                ingredient.ImageUrl = await SaveIngredientImage(vm.ImageFile);
            }

            await _ingredientRepository.AddAsync(ingredient);
            await _ingredientRepository.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"Could not save ingredient. {ex.Message}");
            await FillUnits(vm);
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ingredient = await _ingredientRepository.GetByIdAsync(id);

        if (ingredient is null)
        {
            return NotFound();
        }

        var vm = new IngredientFormVM
        {
            Id = ingredient.Id,
            Name = ingredient.Name,
            CurrentQuantity = ingredient.CurrentQuantity,
            UnitId = ingredient.UnitId,
            ExistingImageUrl = ingredient.ImageUrl
        };

        await FillUnits(vm);

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IngredientFormVM vm)
    {
        if (id != vm.Id)
        {
            return NotFound();
        }

        var ingredient = await _ingredientRepository.GetByIdAsync(id);

        if (ingredient is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            vm.ExistingImageUrl = ingredient.ImageUrl;
            await FillUnits(vm);
            return View(vm);
        }

        try
        {
            ingredient.Name = vm.Name;
            ingredient.CurrentQuantity = vm.CurrentQuantity;
            ingredient.UnitId = vm.UnitId;
            ingredient.UpdatedAt = DateTime.Now;

            if (vm.ImageFile is { Length: > 0 })
            {
                ingredient.ImageUrl = await SaveIngredientImage(vm.ImageFile);
            }

            await _ingredientRepository.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            vm.ExistingImageUrl = ingredient.ImageUrl;
            ModelState.AddModelError(string.Empty, $"Could not save ingredient. {ex.Message}");
            await FillUnits(vm);
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task FillUnits(IngredientFormVM vm)
    {
        var units = await _ingredientRepository.GetUnitsAsync();

        vm.Units = units
            .Select(unit => new SelectListItem
            {
                Value = unit.Id.ToString(),
                Text = unit.Name,
                Selected = unit.Id == vm.UnitId
            })
            .ToList();
    }

    private async Task<string> SaveIngredientImage(IFormFile imageFile)
    {
        var webRootPath = _environment.WebRootPath
            ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsPath = Path.Combine(webRootPath, "upload", "ingredients");
        Directory.CreateDirectory(uploadsPath);

        var extension = Path.GetExtension(imageFile.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsPath, fileName);

        await using var stream = System.IO.File.Create(filePath);
        await imageFile.CopyToAsync(stream);

        return $"/upload/ingredients/{fileName}";
    }
}
