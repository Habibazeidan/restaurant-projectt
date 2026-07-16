using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace restaurant_web_app.ViewModels;

public class IngredientFormVM
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,1)")]
    [Range(0, 999999.9)]
    public decimal CurrentQuantity { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a unit.")]
    public int UnitId { get; set; }

    public IFormFile? ImageFile { get; set; }

    public string? ExistingImageUrl { get; set; }

    public List<SelectListItem> Units { get; set; } = new();
}
