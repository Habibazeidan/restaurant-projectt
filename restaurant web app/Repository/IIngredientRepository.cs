using restaurant_web_app.Models;

namespace restaurant_web_app.Repository;

public interface IIngredientRepository
{
    Task<List<Ingredient>> GetAllWithUnitsAsync();
    Task<Ingredient?> GetByIdAsync(int id);
    Task<List<Unit>> GetUnitsAsync();
    Task AddAsync(Ingredient ingredient);
    Task SaveChangesAsync();
}