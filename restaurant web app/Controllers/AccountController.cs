using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Data;
using restaurant_web_app.Models;
using restaurant_web_app.ViewModels;

namespace restaurant_web_app.Controllers;

public class AccountController : Controller
{
    private readonly RestaurantDbContext _context;

    public AccountController(RestaurantDbContext context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        return View(new LoginVM());
    }

    public IActionResult Signup()
    {
        return View(new SignupVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u =>
                (u.Email == vm.LoginName || u.FullName == vm.LoginName) &&
                u.PasswordHash == vm.Password);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Wrong login or password.");
            return View(vm);
        }

        SaveUserSession(user);

        if (user.Role == "Admin")
        {
            return RedirectToAction("Index", "Meal");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Signup(SignupVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var email = vm.Email.Trim();
        var hasEmail = await _context.Users.AnyAsync(u => u.Email == email);

        if (hasEmail)
        {
            ModelState.AddModelError(nameof(vm.Email), "Email already exists.");
            return View(vm);
        }

        var user = new User
        {
            FullName = vm.FullName.Trim(),
            Email = email,
            PasswordHash = vm.Password,
            Phone = vm.Phone,
            Role = "Guest",
            CreatedAt = DateTime.Now
        };

        user.Addresses.Add(new Address
        {
            Label = "Primary",
            AddressText = vm.PrimaryAddress.Trim(),
            CreatedAt = DateTime.Now
        });

        if (!string.IsNullOrWhiteSpace(vm.SecondaryAddress))
        {
            user.Addresses.Add(new Address
            {
                Label = "Secondary",
                AddressText = vm.SecondaryAddress.Trim(),
                CreatedAt = DateTime.Now
            });
        }

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    private void SaveUserSession(User user)
    {
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserRole", user.Role);

        if (user.Role == "Admin")
        {
            HttpContext.Session.SetInt32("AdminId", user.Id);
        }
    }
}
