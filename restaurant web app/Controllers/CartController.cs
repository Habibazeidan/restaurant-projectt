using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Data;
using restaurant_web_app.Models;
using restaurant_web_app.ViewModels;

namespace restaurant_web_app.Controllers;

[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private const string CartSessionKey = "CartItems";
    private readonly RestaurantDbContext _context;

    public CartController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await BuildCart());
    }

    [HttpGet("addresses")]
    public async Task<IActionResult> GetAddresses()
    {
        var userId = HttpContext.Session.GetInt32("UserId");

        if (userId is null)
        {
            return Unauthorized(new { loginUrl = Url.Action("Login", "Account") });
        }

        var addresses = await _context.Addresses
            .Where(x => x.UserId == userId.Value)
            .OrderBy(x => x.Id)
            .Select(x => new
            {
                id = x.Id,
                label = x.Label,
                addressText = x.AddressText
            })
            .ToListAsync();

        return Ok(addresses);
    }

    [HttpPost("add/{mealId:int}")]
    public async Task<IActionResult> Add(int mealId)
    {
        var exists = await _context.Meals.AnyAsync(x => x.Id == mealId && x.IsActive);

        if (!exists)
        {
            return NotFound(new { message = "Meal not found." });
        }

        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.MealId == mealId);

        if (item is null)
        {
            cart.Add(new CartSessionItem { MealId = mealId, Quantity = 1 });
        }
        else
        {
            item.Quantity += 1;
        }

        SaveCart(cart);
        return Ok(await BuildCart());
    }

    [HttpPost("remove/{mealId:int}")]
    public async Task<IActionResult> Remove(int mealId)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.MealId == mealId);

        if (item is not null)
        {
            item.Quantity -= 1;

            if (item.Quantity <= 0)
            {
                cart.Remove(item);
            }
        }

        SaveCart(cart);
        return Ok(await BuildCart());
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutVM vm)
    {
        var userId = HttpContext.Session.GetInt32("UserId");

        var cart = GetCart();

        if (!cart.Any())
        {
            return BadRequest(new { message = "Cart is empty." });
        }

        var mealIds = cart.Select(x => x.MealId).ToList();
        var meals = await _context.Meals
            .Include(x => x.MealIngredients)
                .ThenInclude(x => x.Ingredient)
            .Where(x => mealIds.Contains(x.Id) && x.IsActive)
            .ToListAsync();

        if (meals.Count != mealIds.Count)
        {
            return BadRequest(new { message = "Some meals are not available." });
        }

        if (userId is null &&
            (string.IsNullOrWhiteSpace(vm.AnonymousName) ||
             string.IsNullOrWhiteSpace(vm.AnonymousPhone) ||
             string.IsNullOrWhiteSpace(vm.AnonymousAddress)))
        {
            return BadRequest(new { message = "Enter name, phone, and address." });
        }

        if (userId is null &&
            !string.IsNullOrWhiteSpace(vm.AnonymousEmail) &&
            await _context.Users.AnyAsync(x => x.Email == vm.AnonymousEmail.Trim()))
        {
            return BadRequest(new { message = "Email already exists. Leave email empty or use another email." });
        }

        var anonymousUser = userId is null ? BuildAnonymousUser(vm) : null;

        var checkoutAddress = userId is null
            ? anonymousUser!.Addresses.First()
            : await GetCheckoutAddress(vm, userId.Value);

        if (checkoutAddress is null)
        {
            return BadRequest(new { message = "Choose an address or add a new one." });
        }

        var ingredientTotals = new Dictionary<int, decimal>();
        var ingredients = new Dictionary<int, Ingredient>();

        foreach (var cartItem in cart)
        {
            var meal = meals.First(x => x.Id == cartItem.MealId);

            foreach (var mealIngredient in meal.MealIngredients)
            {
                var ingredient = mealIngredient.Ingredient;

                if (ingredient is null)
                {
                    continue;
                }

                var neededQuantity = mealIngredient.Quantity * cartItem.Quantity;
                ingredientTotals[ingredient.Id] = ingredientTotals.GetValueOrDefault(ingredient.Id) + neededQuantity;
                ingredients[ingredient.Id] = ingredient;
            }
        }

        foreach (var ingredientTotal in ingredientTotals)
        {
            var ingredient = ingredients[ingredientTotal.Key];

            if (ingredient.CurrentQuantity < ingredientTotal.Value)
            {
                return BadRequest(new { message = $"Not enough {ingredient.Name}." });
            }
        }

        var order = new Order
        {
            Address = checkoutAddress,
            Notes = vm.Notes,
            OrderDate = DateTime.Now,
            CreatedAt = DateTime.Now
        };

        if (anonymousUser is not null)
        {
            order.User = anonymousUser;
            _context.Users.Add(anonymousUser);
        }
        else
        {
            order.UserId = userId!.Value;
        }

        foreach (var cartItem in cart)
        {
            var meal = meals.First(x => x.Id == cartItem.MealId);
            var totalPrice = meal.Price * cartItem.Quantity;

            order.OrderItems.Add(new OrderItem
            {
                MealId = meal.Id,
                Quantity = cartItem.Quantity,
                UnitPrice = meal.Price,
                TotalPrice = totalPrice
            });

            order.TotalPrice += totalPrice;

        }

        foreach (var ingredientTotal in ingredientTotals)
        {
            var ingredient = ingredients[ingredientTotal.Key];
            ingredient.CurrentQuantity -= ingredientTotal.Value;
            ingredient.UpdatedAt = DateTime.Now;
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        SaveCart(new List<CartSessionItem>());

        return Ok(new
        {
            message = "Order created.",
            orderId = order.Id
        });
    }

    private User BuildAnonymousUser(CheckoutVM vm)
    {
        var user = new User
        {
            FullName = vm.AnonymousName!.Trim(),
            Email = GetAnonymousEmail(vm.AnonymousEmail),
            PasswordHash = string.Empty,
            Phone = vm.AnonymousPhone!.Trim(),
            Role = "Anonymous",
            CreatedAt = DateTime.Now
        };

        user.Addresses.Add(new Address
        {
            Label = "Primary",
            AddressText = vm.AnonymousAddress!.Trim(),
            CreatedAt = DateTime.Now
        });

        return user;
    }

    private string GetAnonymousEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return $"anonymous-{Guid.NewGuid():N}@anonymous.local";
        }

        return email.Trim();
    }

    private async Task<Address?> GetCheckoutAddress(CheckoutVM vm, int userId)
    {
        if (!string.IsNullOrWhiteSpace(vm.NewAddress))
        {
            var address = new Address
            {
                UserId = userId,
                Label = "Checkout",
                AddressText = vm.NewAddress.Trim(),
                CreatedAt = DateTime.Now
            };

            _context.Addresses.Add(address);
            return address;
        }

        if (vm.AddressId is null)
        {
            return null;
        }

        return await _context.Addresses
            .FirstOrDefaultAsync(x => x.Id == vm.AddressId.Value && x.UserId == userId);
    }

    private async Task<object> BuildCart()
    {
        var cart = GetCart();
        var mealIds = cart.Select(x => x.MealId).ToList();
        var meals = await _context.Meals
            .Where(x => mealIds.Contains(x.Id))
            .ToListAsync();

        var items = cart
            .Select(x =>
            {
                var meal = meals.FirstOrDefault(m => m.Id == x.MealId);

                if (meal is null)
                {
                    return null;
                }

                return new
                {
                    mealId = meal.Id,
                    name = meal.Name,
                    imageUrl = meal.ImageUrl,
                    price = meal.Price,
                    quantity = x.Quantity,
                    totalPrice = meal.Price * x.Quantity
                };
            })
            .Where(x => x is not null)
            .ToList();

        return new
        {
            items,
            totalPrice = items.Sum(x => x!.totalPrice)
        };
    }

    private List<CartSessionItem> GetCart()
    {
        var json = HttpContext.Session.GetString(CartSessionKey);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<CartSessionItem>();
        }

        return JsonSerializer.Deserialize<List<CartSessionItem>>(json) ?? new List<CartSessionItem>();
    }

    private void SaveCart(List<CartSessionItem> cart)
    {
        HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }

    private class CartSessionItem
    {
        public int MealId { get; set; }
        public int Quantity { get; set; }
    }
}
