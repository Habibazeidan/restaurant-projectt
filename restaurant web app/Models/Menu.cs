namespace restaurant_web_app.Models;

public class Menu
{
    public int Id { get; set; }

    public int MealId { get; set; }
    public Meal? Meal { get; set; }

    public int MealCategoryId { get; set; }
    public MealCategory? MealCategory { get; set; }
}
