using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.Meals.Validation;
using Xunit;

namespace NutritionService.Tests.Features.Meals;

public sealed class MealValidatorTests
{
    private readonly MealValidator _validator = new();

    [Fact]
    public void Validate_ValidMeal_Passes()
    {
        var meal = new Meal
        {
            Name = "Grilled Chicken Salad",
            MealType = MealType.Lunch,
            Calories = 420,
            ProteinGrams = 38.5m,
            IsActive = true
        };

        var result = _validator.Validate(meal);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_BlankName_Fails(string invalidName)
    {
        var meal = new Meal
        {
            Name = invalidName,
            MealType = MealType.Breakfast,
            Calories = 250,
            ProteinGrams = 10m
        };

        var result = _validator.Validate(meal);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Meal.Name));
    }

    [Fact]
    public void Validate_NameExceedingMaxLength_Fails()
    {
        var meal = new Meal
        {
            Name = new string('A', MealValidator.MaxNameLength + 1),
            MealType = MealType.Dinner,
            Calories = 500,
            ProteinGrams = 30m
        };

        var result = _validator.Validate(meal);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Meal.Name));
    }

    [Theory]
    [InlineData((MealType)0)]
    [InlineData((MealType)99)]
    public void Validate_UnsupportedMealType_Fails(MealType invalidType)
    {
        var meal = new Meal
        {
            Name = "Oatmeal",
            MealType = invalidType,
            Calories = 250,
            ProteinGrams = 10m
        };

        var result = _validator.Validate(meal);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Meal.MealType));
    }

    [Fact]
    public void Validate_NegativeCalories_Fails()
    {
        var meal = new Meal
        {
            Name = "Oatmeal",
            MealType = MealType.Breakfast,
            Calories = -1,
            ProteinGrams = 10m
        };

        var result = _validator.Validate(meal);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Meal.Calories));
    }

    [Fact]
    public void Validate_NegativeProteinGrams_Fails()
    {
        var meal = new Meal
        {
            Name = "Oatmeal",
            MealType = MealType.Breakfast,
            Calories = 250,
            ProteinGrams = -0.5m
        };

        var result = _validator.Validate(meal);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Meal.ProteinGrams));
    }
}
