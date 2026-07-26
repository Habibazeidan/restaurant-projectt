using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Data;

namespace restaurant_web_app.Controllers;

[ApiController]
[Route("api/home")]
public class HomeMenuApiController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public HomeMenuApiController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpGet("active-meals")]
    public async Task<IActionResult> GetActiveMeals()
    {
        var categories = await _context.MealCategories
            .Include(c => c.MealCategoryMeals)
                .ThenInclude(x => x.Meal)
                    .ThenInclude(m => m!.MealIngredients)
                        .ThenInclude(mi => mi.Ingredient)
                            .ThenInclude(i => i!.Unit)
            .OrderBy(c => c.Id)
            .ToListAsync();

        var result = categories
            .Select(c => new
            {
                categoryName = c.Name,
                meals = c.MealCategoryMeals
                    .Where(x =>
                        x.Meal != null &&
                        x.Meal.IsActive &&
                        x.Meal.MealIngredients.All(mi =>
                            mi.Ingredient != null &&
                            mi.Ingredient.CurrentQuantity >= mi.Quantity))
                    .Select(x => new
                    {
                        id = x.Meal!.Id,
                        name = x.Meal.Name,
                        price = x.Meal.Price,
                        imageUrl = x.Meal.ImageUrl,
                        description = x.Meal.Description,
                        ingredients = x.Meal.MealIngredients
                            .Select(mi => new
                            {
                                name = mi.Ingredient?.Name,
                                quantity = mi.Quantity,
                                unit = mi.Ingredient?.Unit?.Name
                            })
                            .ToList()
                    })
                    .ToList()
            })
            .Where(c => c.meals.Any())
            .ToList();

        return Ok(result);
    }
}
