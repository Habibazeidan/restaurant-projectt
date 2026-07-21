using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Data;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var admin = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.FullName == vm.AdminName &&
                u.PasswordHash == vm.Password &&
                u.Role == "Admin");

        if (admin is null)
        {
            ModelState.AddModelError(string.Empty, "Wrong admin name or password.");
            return View(vm);
        }

        HttpContext.Session.SetInt32("AdminId", admin.Id);
        HttpContext.Session.SetString("AdminName", admin.FullName);

        return RedirectToAction("Index", "Meal");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
