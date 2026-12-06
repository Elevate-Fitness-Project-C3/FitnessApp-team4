namespace NutritionService.Enums;

public enum MealRecommendationMode
{
    Personalized = 1,      // User has both NutritionGoal and TDEE: ranked by daily calorie share guides.
    GoalOnlyFallback = 2,  // User has NutritionGoal but TDEE is missing/outdated: sorted by goal tendency.
    CatalogFallback = 3    // Neither NutritionGoal nor TDEE is set: returns active meals in catalog order.
}
