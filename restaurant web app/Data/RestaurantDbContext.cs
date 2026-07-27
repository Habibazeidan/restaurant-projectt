using Microsoft.EntityFrameworkCore;
using restaurant_web_app.Models;
using Microsoft.AspNetCore.Http;

namespace restaurant_web_app.Data;

public class RestaurantDbContext : DbContext
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public RestaurantDbContext(
        DbContextOptions<RestaurantDbContext> options,
        IHttpContextAccessor? httpContextAccessor = null) : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<MealCategory> MealCategories => Set<MealCategory>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<MealIngredient> MealIngredients => Set<MealIngredient>();
    public DbSet<Menu> Menu => Set<Menu>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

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

        modelBuilder.Entity<Order>()
            .HasOne(x => x.User)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Address>()
            .HasOne(x => x.User)
            .WithMany(x => x.Addresses)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Address)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.AddressId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(x => x.Order)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(x => x.Meal)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.MealId)
            .OnDelete(DeleteBehavior.Restrict);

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

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FullName = "admin_one",
                Email = "admin_one",
                PasswordHash = "admin_one",
                Role = "Admin",
                CreatedAt = new DateTime(2026, 7, 20)
            },
            new User
            {
                Id = 2,
                FullName = "admin_two",
                Email = "admin_two",
                PasswordHash = "admin_two",
                Role = "Admin",
                CreatedAt = new DateTime(2026, 7, 20)
            }
        );
    }

    public override int SaveChanges()
    {
        SaveAdminId();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveAdminId();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SaveAdminId()
    {
        var adminId = _httpContextAccessor?.HttpContext?.Session.GetInt32("AdminId");

        if (adminId is null)
        {
            return;
        }

        foreach (var entry in ChangeTracker.Entries<Meal>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreateUserId = adminId;
                entry.Entity.UpdateUserId = adminId;
                entry.Entity.CreatedAt = DateTime.Now;
                entry.Entity.UpdatedAt = DateTime.Now;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdateUserId = adminId;
                entry.Entity.UpdatedAt = DateTime.Now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Ingredient>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreateUserId = adminId;
                entry.Entity.UpdateUserId = adminId;
                entry.Entity.CreatedAt = DateTime.Now;
                entry.Entity.UpdatedAt = DateTime.Now;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdateUserId = adminId;
                entry.Entity.UpdatedAt = DateTime.Now;
            }
        }
    }
}

