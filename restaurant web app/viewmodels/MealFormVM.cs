using Microsoft.AspNetCore.Mvc.Rendering;

namespace restaurant_web_app.ViewModels;

public class MealFormVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public IFormFile? ImageFile { get; set; }
    public string? ExistingImageUrl { get; set; }
    public bool RemoveImage { get; set; }

    public List<int> SelectedCategoryIds { get; set; } = new();
    public List<SelectListItem> Categories { get; set; } = new();

    public List<MealIngredientInputVM> Ingredients { get; set; } = new();
}
