using System.ComponentModel.DataAnnotations.Schema;

namespace restaurant_web_app.Models;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentQuantity { get; set; }

    public int UnitId { get; set; }
    public Unit? Unit { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public ICollection<MealIngredient> MealIngredients { get; set; } = new List<MealIngredient>();
}