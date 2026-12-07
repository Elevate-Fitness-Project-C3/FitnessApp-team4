using Microsoft.EntityFrameworkCore;
using NutritionService.Data;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Repositories;
using Xunit;

namespace NutritionService.Tests.Repositories;

public sealed class MealRepositoryTests
{
    private static NutritionDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<NutritionDbContext>()
            .UseSqlServer("Server=localhost;Database=NutritionUnitTests;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        return new NutritionDbContext(options);
    }

    [Fact]
    public void Add_ValidMeal_AssignsIdAndTimestampsAndTracksAdded()
    {
        using var context = CreateContext();
        var repository = new MealRepository(context);

        var meal = new Meal
        {
            Id = Guid.Empty,
            Name = "Grilled Chicken Bowl",
            MealType = MealType.Lunch,
            Calories = 450,
            ProteinGrams = 42.5m
        };

        repository.Add(meal);

        Assert.NotEqual(Guid.Empty, meal.Id);
        Assert.True(meal.IsActive);
        Assert.NotEqual(default, meal.CreatedAtUtc);
        Assert.Equal(meal.CreatedAtUtc, meal.UpdatedAtUtc);
        Assert.Equal(EntityState.Added, context.Entry(meal).State);
    }

    [Fact]
    public void Update_ValidMeal_UpdatesTimestampAndTracksModified()
    {
        using var context = CreateContext();
        var repository = new MealRepository(context);
        var createdAt = new DateTime(2026, 12, 4, 8, 0, 0, DateTimeKind.Utc);

        var meal = new Meal
        {
            Id = Guid.NewGuid(),
            Name = "Oatmeal",
            MealType = MealType.Breakfast,
            Calories = 280,
            ProteinGrams = 12m,
            CreatedAtUtc = createdAt,
            UpdatedAtUtc = createdAt
        };

        repository.Update(meal);

        Assert.Equal(createdAt, meal.CreatedAtUtc);
        Assert.True(meal.UpdatedAtUtc > createdAt);
        Assert.Equal(EntityState.Modified, context.Entry(meal).State);
    }

    [Fact]
    public void Deactivate_ValidMeal_SetsIsActiveFalseAndPreservesExistingId()
    {
        using var context = CreateContext();
        var repository = new MealRepository(context);
        var originalId = Guid.NewGuid();
        var createdAt = new DateTime(2026, 12, 4, 8, 0, 0, DateTimeKind.Utc);

        var meal = new Meal
        {
            Id = originalId,
            Name = "Greek Yogurt",
            MealType = MealType.Snack,
            Calories = 180,
            ProteinGrams = 18m,
            IsActive = true,
            CreatedAtUtc = createdAt,
            UpdatedAtUtc = createdAt
        };

        repository.Deactivate(meal);

        Assert.Equal(originalId, meal.Id);
        Assert.False(meal.IsActive);
        Assert.Equal(createdAt, meal.CreatedAtUtc);
        Assert.True(meal.UpdatedAtUtc > createdAt);
        Assert.Equal(EntityState.Modified, context.Entry(meal).State);
    }

    [Fact]
    public void WriteMethods_NullEntity_ThrowsArgumentNullException()
    {
        using var context = CreateContext();
        var repository = new MealRepository(context);

        Assert.Throws<ArgumentNullException>(() => repository.Add(null!));
        Assert.Throws<ArgumentNullException>(() => repository.Update(null!));
        Assert.Throws<ArgumentNullException>(() => repository.Deactivate(null!));
    }

    [Fact]
    public void MealModelConfiguration_NameIndexIsUnique()
    {
        using var context = CreateContext();
        var mealEntityType = context.Model.FindEntityType(typeof(Meal));
        Assert.NotNull(mealEntityType);

        var nameIndex = mealEntityType.GetIndexes()
            .SingleOrDefault(i => i.GetDatabaseName() == "IX_Meals_Name");

        Assert.NotNull(nameIndex);
        Assert.True(nameIndex.IsUnique);
    }
}
