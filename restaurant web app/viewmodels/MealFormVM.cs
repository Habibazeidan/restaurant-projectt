using Microsoft.AspNetCore.Mvc.Rendering;

namespace restaurant_web_app.ViewModels;

public class MealFormVM
{
    public const string RequiredFieldsMessage = "Cannot add item please enter the name, price, image, choose category, or add ingredients";
    public const string PriceMinimumMessage = "Minimum price is 1 EGP.";
    public const string ImageRequiredMessage = "Please add an image.";
    public const string CategoryRequiredMessage = "Please choose at least one category.";
    public const string IngredientRequiredMessage = "Please choose at least one ingredient.";

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public IFormFile? ImageFile { get; set; }
    public string? ExistingImageUrl { get; set; }
    public bool RemoveImage { get; set; }

    public List<int> SelectedCategoryIds { get; set; } = new();
    public List<SelectListItem> Categories { get; set; } = new();

    public List<MealIngredientInputVM> Ingredients { get; set; } = new();
}
