using NutritionService.Entities;
using NutritionService.Enums;

namespace NutritionService.Data.Configurations;

/// <summary>
/// Starter meal catalog inserted through EF Core HasData so a fresh NutritionDb
/// always has meals to browse. IDs and timestamps are fixed so the migration stays deterministic.
/// </summary>
public static class MealSeedData
{
    private static readonly DateTime SeededAtUtc = new(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc);

    public static IReadOnlyList<Meal> Meals { get; } =
    [
        Create("a1000000-0000-0000-0000-000000000001", "Oatmeal with Banana", MealType.Breakfast, 350, 10m),
        Create("a1000000-0000-0000-0000-000000000002", "Scrambled Eggs with Toast", MealType.Breakfast, 400, 24m),
        Create("a1000000-0000-0000-0000-000000000003", "Greek Yogurt with Berries", MealType.Breakfast, 250, 18m),
        Create("a1000000-0000-0000-0000-000000000004", "Protein Pancakes", MealType.Breakfast, 420, 30m),

        Create("a1000000-0000-0000-0000-000000000005", "Grilled Chicken Rice Bowl", MealType.Lunch, 550, 45m),
        Create("a1000000-0000-0000-0000-000000000006", "Tuna Salad Sandwich", MealType.Lunch, 450, 32m),
        Create("a1000000-0000-0000-0000-000000000007", "Lentil Soup with Bread", MealType.Lunch, 400, 20m),
        Create("a1000000-0000-0000-0000-000000000008", "Beef Kofta with Vegetables", MealType.Lunch, 600, 40m),

        Create("a1000000-0000-0000-0000-000000000009", "Baked Salmon with Vegetables", MealType.Dinner, 520, 38m),
        Create("a1000000-0000-0000-0000-000000000010", "Chicken Stir Fry", MealType.Dinner, 480, 40m),
        Create("a1000000-0000-0000-0000-000000000011", "Vegetable Omelette", MealType.Dinner, 380, 26m),
        Create("a1000000-0000-0000-0000-000000000012", "Turkey Meatballs with Pasta", MealType.Dinner, 580, 42m),

        Create("a1000000-0000-0000-0000-000000000013", "Apple with Peanut Butter", MealType.Snack, 200, 6m),
        Create("a1000000-0000-0000-0000-000000000014", "Boiled Eggs (2)", MealType.Snack, 160, 12m),
        Create("a1000000-0000-0000-0000-000000000015", "Cottage Cheese Cup", MealType.Snack, 180, 20m),
        Create("a1000000-0000-0000-0000-000000000016", "Mixed Nuts", MealType.Snack, 220, 7m)
    ];

    private static Meal Create(string id, string name, MealType mealType, int calories, decimal proteinGrams) =>
        new()
        {
            Id = Guid.Parse(id),
            Name = name,
            MealType = mealType,
            Calories = calories,
            ProteinGrams = proteinGrams,
            IsActive = true,
            CreatedAtUtc = SeededAtUtc,
            UpdatedAtUtc = SeededAtUtc
        };
}
