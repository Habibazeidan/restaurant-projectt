using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Models;

namespace restaurant_web_app.Data;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options) { }

    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<MealCategory> MealCategories => Set<MealCategory>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<MealIngredient> MealIngredients => Set<MealIngredient>();
    public DbSet<Menu> Menu => Set<Menu>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MealIngredient>()
            .HasIndex(x => new { x.MealId, x.IngredientId })
            .IsUnique();

        modelBuilder.Entity<Menu>()
            .HasIndex(x => new { x.MealId, x.MealCategoryId })
            .IsUnique();

        modelBuilder.Entity<Menu>()
            .HasOne(x => x.Meal)
            .WithMany(x => x.MealCategoryMeals)
            .HasForeignKey(x => x.MealId);

        modelBuilder.Entity<Menu>()
            .HasOne(x => x.MealCategory)
            .WithMany(x => x.MealCategoryMeals)
            .HasForeignKey(x => x.MealCategoryId);

        modelBuilder.Entity<Ingredient>()
            .HasOne(x => x.CreateUser)
            .WithMany()
            .HasForeignKey(x => x.CreateUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ingredient>()
            .HasOne(x => x.UpdateUser)
            .WithMany()
            .HasForeignKey(x => x.UpdateUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Meal>()
            .HasOne(x => x.CreateUser)
            .WithMany()
            .HasForeignKey(x => x.CreateUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Meal>()
            .HasOne(x => x.UpdateUser)
            .WithMany()
            .HasForeignKey(x => x.UpdateUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<MealCategory>().HasData(
            new MealCategory { Id = 1, Name = "Breakfast" },
            new MealCategory { Id = 2, Name = "Lunch" },
            new MealCategory { Id = 3, Name = "Dessert" },
            new MealCategory { Id = 4, Name = "Dinner" },
            new MealCategory { Id = 5, Name = "Drinks" }
        );

        modelBuilder.Entity<Unit>().HasData(
            new Unit { Id = 1, Name = "Gram" },
            new Unit { Id = 2, Name = "Kilogram" },
            new Unit { Id = 3, Name = "Milliliter" },
            new Unit { Id = 4, Name = "Liter" },
            new Unit { Id = 5, Name = "Piece" }
        );
    }
}

