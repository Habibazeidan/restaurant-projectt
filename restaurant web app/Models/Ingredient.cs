using System.ComponentModel.DataAnnotations.Schema;

namespace restaurant_web_app.Models;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,1)")]
    public decimal CurrentQuantity { get; set; }
    public string? ImageUrl { get; set; }

    public int UnitId { get; set; }
    public Unit? Unit { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public int? CreateUserId { get; set; }
    public User? CreateUser { get; set; }

    public int? UpdateUserId { get; set; }
    public User? UpdateUser { get; set; }

    public ICollection<MealIngredient> MealIngredients { get; set; } = new List<MealIngredient>();
}
