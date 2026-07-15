using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Models;

namespace restaurant_web_app.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        await context.Database.MigrateAsync();
        await SeedIngredientsAsync(context);
        await SeedMealsAsync(context);
    }

    private static async Task SeedIngredientsAsync(RestaurantDbContext context)
    {
        if (await context.Ingredients.AnyAsync())
        {
            return;
        }

        var random = new Random(42);
        var ingredients = new[]
        {
            ("Eggs", 5),
            ("Chicken Breast", 2),
            ("Beef Patty", 2),
            ("Pasta", 2),
            ("Rice", 2),
            ("Tomato", 2),
            ("Lettuce", 2),
            ("Cheese", 2),
            ("Milk", 4),
            ("Coffee Beans", 1),
            ("Chocolate", 2),
            ("Flour", 2),
            ("Orange Juice", 4),
            ("Potatoes", 2)
        };

        foreach (var (name, unitId) in ingredients)
        {
            context.Ingredients.Add(new Ingredient
            {
                Name = name,
                UnitId = unitId,
                CurrentQuantity = random.Next(15, 150),
                UpdatedAt = DateTime.Now
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedMealsAsync(RestaurantDbContext context)
    {
        if (await context.Meals.AnyAsync())
        {
            return;
        }

        var random = new Random(84);
        var ingredientIds = await context.Ingredients
            .Select(x => x.Id)
            .ToListAsync();

        var meals = new[]
        {
            new SeedMeal("Classic Omelette", "Eggs, cheese, and herbs served warm.", 7.50m, 1),
            new SeedMeal("Chicken Rice Bowl", "Grilled chicken with rice and tomato salad.", 12.00m, 2),
            new SeedMeal("Beef Burger", "Seared beef patty with cheese, lettuce, and fries.", 13.50m, 2),
            new SeedMeal("Creamy Pasta", "Pasta tossed in a rich milk and cheese sauce.", 11.00m, 4),
            new SeedMeal("Chocolate Cake", "Soft chocolate cake with a dark cocoa finish.", 6.75m, 3),
            new SeedMeal("Fresh Orange Juice", "Cold pressed orange juice.", 4.25m, 5),
            new SeedMeal("House Coffee", "Fresh brewed coffee with a clean roast.", 3.50m, 5),
            new SeedMeal("Dinner Chicken Plate", "Chicken breast with potatoes and seasonal salad.", 14.00m, 4)
        };

        foreach (var seedMeal in meals)
        {
            var meal = new Meal
            {
                Name = seedMeal.Name,
                Description = seedMeal.Description,
                Price = seedMeal.Price,
                IsActive = random.NextDouble() > 0.15
            };

            meal.MealCategoryMeals.Add(new Menu
            {
                MealCategoryId = seedMeal.CategoryId
            });

            foreach (var ingredientId in ingredientIds.OrderBy(_ => random.Next()).Take(3))
            {
                meal.MealIngredients.Add(new MealIngredient
                {
                    IngredientId = ingredientId,
                    Quantity = Math.Round((decimal)(random.NextDouble() * 4 + 1), 2)
                });
            }

            context.Meals.Add(meal);
        }

        await context.SaveChangesAsync();
    }

    private sealed record SeedMeal(string Name, string Description, decimal Price, int CategoryId);
}
