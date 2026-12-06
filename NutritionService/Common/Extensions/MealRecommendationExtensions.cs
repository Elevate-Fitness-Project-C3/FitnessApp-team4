using NutritionService.Features.MealRecommendations.Policies;
using NutritionService.Features.MealRecommendations.Validation;

namespace NutritionService.Common.Extensions;

// Grouped here instead of Program.cs purely to keep Program.cs clean and organized.
public static class MealRecommendationExtensions
{
    public static IServiceCollection AddMealRecommendationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var validator = new MealRecommendationPolicyOptionsValidator();

        services.AddOptions<MealRecommendationPolicyOptions>()
            .Bind(configuration.GetSection(MealRecommendationPolicyOptions.SectionName))
            .Validate(
                options => validator.Validate(options).IsValid,
                "Invalid MealRecommendationPolicy configuration.")
            .ValidateOnStart();

        services.AddScoped<IMealRecommendationPolicy, MealRecommendationPolicy>();

        return services;
    }
}
