using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Dtos;
using NutritionService.Features.MealRecommendations.Dtos;
using NutritionService.Features.Meals.Dtos;

namespace NutritionService.Features.MealRecommendations.Policies;

public interface IMealRecommendationPolicy
{
    GetMealRecommendationsDto BuildRecommendations(
        IReadOnlyList<MealDetailsDto> activeMeals,
        DailyCalorieTargetDto calorieTarget,
        MealType? requestedMealType,
        int? requestedLimit);
}
