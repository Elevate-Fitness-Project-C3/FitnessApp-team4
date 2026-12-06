using NutritionService.Entities;
using NutritionService.Enums;

namespace NutritionService.Features.Meals.Dtos;

public sealed record MealDetailsDto(
    Guid Id,
    string Name,
    MealType MealType,
    int Calories,
    string CaloriesUnit,
    decimal ProteinGrams,
    string ProteinUnit,
    bool IsActive,
    DateTime UpdatedAtUtc)
{
    public static MealDetailsDto FromDto(MealDto meal) =>
        new(
            meal.Id,
            meal.Name,
            meal.MealType,
            meal.Calories,
            MealUnits.Calories,
            meal.ProteinGrams,
            MealUnits.Protein,
            meal.IsActive,
            meal.UpdatedAtUtc);

    public static MealDetailsDto FromEntity(Meal meal) =>
        new(
            meal.Id,
            meal.Name,
            meal.MealType,
            meal.Calories,
            MealUnits.Calories,
            meal.ProteinGrams,
            MealUnits.Protein,
            meal.IsActive,
            meal.UpdatedAtUtc);
}
