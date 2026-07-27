using System.ComponentModel.DataAnnotations;

namespace restaurant_web_app.ViewModels;

public class SignupVM
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    public string? Phone { get; set; }

    [Required]
    public string PrimaryAddress { get; set; } = string.Empty;

    public string? SecondaryAddress { get; set; }
}
