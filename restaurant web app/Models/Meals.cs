using System.ComponentModel.DataAnnotations.Schema;

namespace restaurant_web_app.Models;

public class Meal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Menu> MealCategoryMeals { get; set; } = new List<Menu>();


    public ICollection<MealIngredient> MealIngredients { get; set; } = new List<MealIngredient>();
}