using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Data;
using restaurant_web_app.Models;

namespace restaurant_web_app.Repository;

public class IngredientRepository : IIngredientRepository
{
    private readonly RestaurantDbContext _context;

    public IngredientRepository(RestaurantDbContext context)
    {
        _context = context;
    }

    public Task<List<Ingredient>> GetAllWithUnitsAsync()
    {
        return _context.Ingredients
            .Include(i => i.Unit)
            .OrderBy(i => i.Name)
            .ToListAsync();
    }

    public Task<Ingredient?> GetByIdAsync(int id)
    {
        return _context.Ingredients
            .Include(i => i.Unit)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public Task<List<Unit>> GetUnitsAsync()
    {
        return _context.Units
            .OrderBy(u => u.Name)
            .ToListAsync();
    }

    public async Task AddAsync(Ingredient ingredient)
    {
        await _context.Ingredients.AddAsync(ingredient);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}