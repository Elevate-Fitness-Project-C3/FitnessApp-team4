using NutritionService.Enums;

namespace NutritionService.Entities;

public class Meal : BaseEntity
{
    public string Name { get; set; } = null!;

    public MealType MealType { get; set; }

    public int Calories { get; set; }

    public decimal ProteinGrams { get; set; }

    public bool IsActive { get; set; } = true;
}
