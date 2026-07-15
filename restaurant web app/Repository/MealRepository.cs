using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Data;
using restaurant_web_app.Models;

namespace restaurant_web_app.Repository;

public class MealRepository : IMealRepository
{
    private readonly RestaurantDbContext _context;

    public MealRepository(RestaurantDbContext context)
    {
        _context = context;
    }

    public Task<List<MealCategory>> GetCategoriesWithMealsAsync()
    {
        return _context.MealCategories
            .Include(c => c.MealCategoryMeals)
                .ThenInclude(menu => menu.Meal)
                    .ThenInclude(meal => meal!.MealIngredients)
                        .ThenInclude(mi => mi.Ingredient)
                            .ThenInclude(i => i!.Unit)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public Task<List<MealCategory>> GetCategoriesAsync()
    {
        return _context.MealCategories
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public Task<List<Ingredient>> GetIngredientsWithUnitsAsync()
    {
        return _context.Ingredients
            .Include(i => i.Unit)
            .OrderBy(i => i.Name)
            .ToListAsync();
    }

    public Task<Meal?> GetMealForEditAsync(int id)
    {
        return _context.Meals
            .Include(x => x.MealCategoryMeals)
            .Include(x => x.MealIngredients)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<Meal?> FindMealAsync(int id)
    {
        return _context.Meals.FindAsync(id).AsTask();
    }

    public async Task AddMealAsync(Meal meal)
    {
        await _context.Meals.AddAsync(meal);
    }

    public void RemoveMenuLinks(IEnumerable<Menu> menuLinks)
    {
        _context.Menu.RemoveRange(menuLinks);
    }

    public void RemoveMealIngredientLinks(IEnumerable<MealIngredient> mealIngredientLinks)
    {
        _context.MealIngredients.RemoveRange(mealIngredientLinks);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
