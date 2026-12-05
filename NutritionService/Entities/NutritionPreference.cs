using NutritionService.Enums;

namespace NutritionService.Entities;

public class NutritionPreference : BaseEntity
{
    public string UserId { get; set; } = null!;

    public NutritionGoal Goal { get; set; }
}
