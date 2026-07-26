using System.ComponentModel.DataAnnotations;

namespace restaurant_web_app.ViewModels;

public class LoginVM
{
    [Required]
    public string LoginName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
