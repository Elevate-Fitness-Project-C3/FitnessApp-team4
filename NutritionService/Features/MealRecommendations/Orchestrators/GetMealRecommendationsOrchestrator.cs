using MediatR;
using NutritionService.Common.Responses;
using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Dtos;
using NutritionService.Features.CalorieTargets.Orchestrators;
using NutritionService.Features.MealRecommendations.Dtos;
using NutritionService.Features.MealRecommendations.Policies;
using NutritionService.Features.Meals.Queries;

namespace NutritionService.Features.MealRecommendations.Orchestrators;

public sealed record GetMealRecommendationsRequest(
    MealType? MealType,
    int? Limit)
    : IRequest<RequestResponse<GetMealRecommendationsDto>>;

/// <summary>
/// Application Orchestrator coordinating active meal catalog browsing (NT-03),
/// daily calorie target calculation (NT-02 / NT-01), and the deterministic
/// recommendation policy without accessing any Repository or calling self-HTTP.
/// </summary>
public sealed class GetMealRecommendationsOrchestrator(
    // Used to call other Queries and Orchestrators inside NutritionService 
    IMediator mediator,
    // Contains the rules that sort the meals and write the reason for each meal.
    IMealRecommendationPolicy recommendationPolicy)
    : IRequestHandler<GetMealRecommendationsRequest, RequestResponse<GetMealRecommendationsDto>>
{
    public async Task<RequestResponse<GetMealRecommendationsDto>> Handle(
        GetMealRecommendationsRequest request,
        CancellationToken cancellationToken)
    {
        // Step 1: Ask NT-03 (BrowseMealsQuery) for all active meals from NutritionDb.
        var mealsResponse = await mediator.Send(
            new BrowseMealsQuery(request.MealType, Search: null, MaxCalories: null),
            cancellationToken);

        // If reading meals failed, stop here and return the error.
        if (!mealsResponse.Success || mealsResponse.Data is null)
        {
            return RequestResponse<GetMealRecommendationsDto>.Fail(
                mealsResponse.Message ?? "Unable to retrieve active meals.",
                mealsResponse.ErrorType);
        }

        // Step 2: Ask NT-02 (GetDailyCalorieTargetOrchestrator) for the user's goal and daily calories.
        // Inside NT-02, it reads the goal from NutritionDb (NT-01) and asks FitnessProfileService for TDEE.
        var targetResponse = await mediator.Send(
            new GetDailyCalorieTargetRequest(),
            cancellationToken);

        // Step 3: If NT-02 could not give a target, create an "Unavailable" object so we can still show catalog meals.
        var calorieTarget = targetResponse.Success && targetResponse.Data is not null
            ? targetResponse.Data
            : new DailyCalorieTargetDto(
                Status: CalorieTargetStatus.Unavailable,
                UnavailableReason: CalorieTargetUnavailableReason.TdeeUnavailable,
                Goal: null,
                BaselineTdeeKcal: null,
                EstimatedDailyCaloriesKcal: null,
                AdjustmentKcal: null,
                Unit: null,
                IsGeneralEstimate: true,
                Disclaimer: null,
                ActionGuidance: targetResponse.Message,
                TdeeCalculatedAtUtc: null);

        // Step 4: Send the active meals and the target (or fallback) to MealRecommendationPolicy to sort and explain them.
        var recommendations = recommendationPolicy.BuildRecommendations(
            mealsResponse.Data.Items,
            calorieTarget,
            request.MealType,
            request.Limit);

        // Step 5: Pick a clear message for the user based on the mode (Personalized, GoalOnlyFallback, or CatalogFallback).
        var message = recommendations.TotalCount == 0
            ? "No active meals are currently available for recommendations."
            : recommendations.Mode switch
            {
                MealRecommendationMode.Personalized =>
                    "Personalized meal recommendations retrieved successfully.",
                MealRecommendationMode.GoalOnlyFallback =>
                    "Showing active meals sorted by your nutrition goal. Complete or update your Fitness Profile to include daily calorie target suitability.",
                _ =>
                    "Showing active catalog meals. Set your nutrition goal and complete your Fitness Profile for personalized recommendations."
            };

        // Step 6: Return the final result inside RequestResponse (the Endpoint will map it to ViewModel).
        return RequestResponse<GetMealRecommendationsDto>.Ok(recommendations, message);
    }
}
