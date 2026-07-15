using restaurant_web_app.Models;

namespace restaurant_web_app.Repository;

public interface IMealRepository
{
    Task<List<MealCategory>> GetCategoriesWithMealsAsync();
    Task<List<MealCategory>> GetCategoriesAsync();
    Task<List<Ingredient>> GetIngredientsWithUnitsAsync();
    Task<Meal?> GetMealForEditAsync(int id);
    Task<Meal?> FindMealAsync(int id);
    Task AddMealAsync(Meal meal);
    void RemoveMenuLinks(IEnumerable<Menu> menuLinks);
    void RemoveMealIngredientLinks(IEnumerable<MealIngredient> mealIngredientLinks);
    Task SaveChangesAsync();
}
