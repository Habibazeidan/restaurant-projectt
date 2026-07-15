namespace restaurant_web_app.ViewModels;

public class MealIngredientInputVM
{
    public int IngredientId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
    public decimal? Quantity { get; set; }
}