using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Dtos;

namespace NutritionService.Features.CalorieTargets.Policies;

public interface ICalorieTargetPolicy
{
    CalorieTargetCalculationResultDto Calculate(NutritionGoal goal, decimal baselineTdeeKcal);
}
