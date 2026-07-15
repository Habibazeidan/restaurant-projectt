using System.ComponentModel.DataAnnotations.Schema;

namespace restaurant_web_app.Models;

public class MealIngredient
{
    public int Id { get; set; }

    public int MealId { get; set; }
    public Meal? Meal { get; set; }

    public int IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Quantity { get; set; }
}