namespace restaurant_web_app.Models;

public class MealCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Menu> MealCategoryMeals { get; set; } = new List<Menu>();
}