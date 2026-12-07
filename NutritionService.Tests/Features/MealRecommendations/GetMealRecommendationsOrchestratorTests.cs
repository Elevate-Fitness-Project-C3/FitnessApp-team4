using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NutritionService.Common.CurrentUser;
using NutritionService.Common.Extensions;
using NutritionService.Common.Integrations.FitnessProfile;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Policies;
using NutritionService.Features.MealRecommendations.Orchestrators;
using NutritionService.Features.MealRecommendations.Policies;
using NutritionService.Features.NutritionPreferences.Queries;
using NutritionService.Repositories;
using NutritionService.Tests.Features.Meals;
using NutritionService.Tests.Features.NutritionPreferences;
using Xunit;

namespace NutritionService.Tests.Features.MealRecommendations;

public sealed class GetMealRecommendationsOrchestratorTests
{
    [Fact]
    public async Task Handle_WhenGoalAndTdeeExist_ReturnsPersonalizedActiveMealsAndRespectsFilters()
    {
        var prefRepo = new InMemoryNutritionPreferenceRepository();
        prefRepo.Add(new NutritionPreference
        {
            UserId = "user-1",
            Goal = NutritionGoal.GradualLoss,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });

        var mealRepo = CreateSeededMealRepository();
        var tdeeClient = new StubFitnessProfileClient(new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.Available,
            TdeeKcal: 2600m, // GradualLoss => 2300 kcal/day
            CalculatedAtUtc: DateTime.UtcNow,
            Guidance: null));

        var mediator = BuildMediator(prefRepo, mealRepo, "user-1", tdeeClient);

        var response = await mediator.Send(new GetMealRecommendationsRequest(MealType.Lunch, Limit: 2));

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(MealRecommendationMode.Personalized, response.Data.Mode);
        Assert.True(response.Data.IsPersonalized);
        Assert.Equal(2300, response.Data.EstimatedDailyCaloriesKcal);
        Assert.Equal(2, response.Data.TotalCount);
        Assert.All(response.Data.Items, item =>
        {
            Assert.Equal(MealType.Lunch, item.MealType);
            Assert.Equal("kcal", item.CaloriesUnit);
            Assert.Equal("g", item.ProteinUnit);
            Assert.NotNull(item.PercentOfDailyTarget);
            Assert.False(string.IsNullOrWhiteSpace(item.Reason));
        });
        Assert.DoesNotContain(response.Data.Items, item => item.Name == "Deactivated Lunch");
    }

    [Fact]
    public async Task Handle_WhenTdeeUnavailable_FallsBackToGoalSortedActiveMealsWithoutError()
    {
        var prefRepo = new InMemoryNutritionPreferenceRepository();
        prefRepo.Add(new NutritionPreference
        {
            UserId = "user-1",
            Goal = NutritionGoal.GradualGain,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });

        var mealRepo = CreateSeededMealRepository();
        var tdeeClient = new StubFitnessProfileClient(new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.ProfileIncomplete,
            TdeeKcal: null,
            CalculatedAtUtc: null,
            Guidance: "Please complete your Fitness Profile."));

        var mediator = BuildMediator(prefRepo, mealRepo, "user-1", tdeeClient);

        var response = await mediator.Send(new GetMealRecommendationsRequest(MealType.Lunch, Limit: null));

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(MealRecommendationMode.GoalOnlyFallback, response.Data.Mode);
        Assert.False(response.Data.IsPersonalized);
        Assert.Equal(CalorieTargetUnavailableReason.ProfileIncomplete, response.Data.MissingDataReason);
        Assert.Equal("Please complete your Fitness Profile.", response.Data.ActionGuidance);
        Assert.Equal(3, response.Data.TotalCount);
        Assert.Equal("Beef Kofta with Vegetables", response.Data.Items[0].Name); // highest calories first for GradualGain
        Assert.DoesNotContain(response.Data.Items, item => item.Name == "Deactivated Lunch");
    }

    [Fact]
    public async Task Handle_WhenGoalNotSet_FallsBackToActiveCatalogAndIndicatesMissingGoal()
    {
        var prefRepo = new InMemoryNutritionPreferenceRepository();
        var mealRepo = CreateSeededMealRepository();
        var tdeeClient = new StubFitnessProfileClient(new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.Available,
            TdeeKcal: 2500m,
            CalculatedAtUtc: DateTime.UtcNow,
            Guidance: null));

        var mediator = BuildMediator(prefRepo, mealRepo, "user-1", tdeeClient);

        var response = await mediator.Send(new GetMealRecommendationsRequest(MealType: null, Limit: null));

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(MealRecommendationMode.CatalogFallback, response.Data.Mode);
        Assert.False(response.Data.IsPersonalized);
        Assert.Equal(CalorieTargetUnavailableReason.NutritionGoalNotSet, response.Data.MissingDataReason);
        Assert.Equal(4, response.Data.TotalCount);
        Assert.DoesNotContain(response.Data.Items, item => item.Name == "Deactivated Lunch");
    }

    [Fact]
    public async Task Handle_WhenFitnessProfileServiceUnavailable_ActivatesGoalOnlyFallbackWithoutCrashing()
    {
        var prefRepo = new InMemoryNutritionPreferenceRepository();
        prefRepo.Add(new NutritionPreference
        {
            UserId = "user-1",
            Goal = NutritionGoal.GradualLoss,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });

        var mealRepo = CreateSeededMealRepository();
        var tdeeClient = new StubFitnessProfileClient(new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.ServiceUnavailable,
            TdeeKcal: null,
            CalculatedAtUtc: null,
            Guidance: "Fitness Profile Service is currently unavailable."));

        var mediator = BuildMediator(prefRepo, mealRepo, "user-1", tdeeClient);

        var response = await mediator.Send(new GetMealRecommendationsRequest(MealType.Lunch, Limit: null));

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(MealRecommendationMode.GoalOnlyFallback, response.Data.Mode);
        Assert.False(response.Data.IsPersonalized);
        Assert.Equal(CalorieTargetUnavailableReason.FitnessProfileServiceUnavailable, response.Data.MissingDataReason);
        Assert.Equal(3, response.Data.TotalCount);
        Assert.Equal("Lentil Soup with Bread", response.Data.Items[0].Name); // lowest calories first for GradualLoss
    }

    [Fact]
    public void AddMealRecommendationServices_WithValidConfiguration_ResolvesPolicy()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MealRecommendationPolicy:BreakfastShare"] = "0.25",
                ["MealRecommendationPolicy:LunchShare"] = "0.35",
                ["MealRecommendationPolicy:DinnerShare"] = "0.30",
                ["MealRecommendationPolicy:SnackShare"] = "0.10",
                ["MealRecommendationPolicy:DefaultLimit"] = "20",
                ["MealRecommendationPolicy:MaxLimit"] = "50",
                ["MealRecommendationPolicy:SingleMealDisclaimer"] = "Single meal estimate only."
            })
            .Build();

        var services = new ServiceCollection();
        services.AddMealRecommendationServices(config);

        using var provider = services.BuildServiceProvider();

        var policy = provider.GetRequiredService<IMealRecommendationPolicy>();
        var options = provider.GetRequiredService<IOptions<MealRecommendationPolicyOptions>>().Value;

        Assert.NotNull(policy);
        Assert.Equal(0.35m, options.LunchShare);
    }

    private static InMemoryMealRepository CreateSeededMealRepository()
    {
        var repo = new InMemoryMealRepository();
        repo.Add(new Meal { Name = "Oatmeal with Banana", MealType = MealType.Breakfast, Calories = 350, ProteinGrams = 10m, IsActive = true });
        repo.Add(new Meal { Name = "Lentil Soup with Bread", MealType = MealType.Lunch, Calories = 400, ProteinGrams = 20m, IsActive = true });
        repo.Add(new Meal { Name = "Grilled Chicken Rice Bowl", MealType = MealType.Lunch, Calories = 550, ProteinGrams = 45m, IsActive = true });
        repo.Add(new Meal { Name = "Beef Kofta with Vegetables", MealType = MealType.Lunch, Calories = 600, ProteinGrams = 40m, IsActive = true });
        repo.Add(new Meal { Name = "Deactivated Lunch", MealType = MealType.Lunch, Calories = 450, ProteinGrams = 50m, IsActive = false });
        return repo;
    }

    private static IMediator BuildMediator(
        INutritionPreferenceRepository preferenceRepository,
        IMealRepository mealRepository,
        string userId,
        IFitnessProfileClient fitnessProfileClient)
    {
        var services = new ServiceCollection();

        services.AddSingleton(preferenceRepository);
        services.AddSingleton(mealRepository);
        services.AddSingleton<ICurrentUserService>(new FakeCurrentUserService(userId));
        services.AddSingleton(fitnessProfileClient);
        services.AddSingleton(Options.Create(new CalorieTargetPolicyOptions()));
        services.AddSingleton<ICalorieTargetPolicy, CalorieTargetPolicy>();
        services.AddSingleton(Options.Create(new MealRecommendationPolicyOptions()));
        services.AddSingleton<IMealRecommendationPolicy, MealRecommendationPolicy>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(GetMyNutritionPreferenceQuery).Assembly);
        });

        return services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    private sealed class StubFitnessProfileClient(FitnessProfileTdeeResultDto result) : IFitnessProfileClient
    {
        public Task<FitnessProfileTdeeResultDto> GetCurrentTdeeAsync(CancellationToken cancellationToken) =>
            Task.FromResult(result);
    }
}
