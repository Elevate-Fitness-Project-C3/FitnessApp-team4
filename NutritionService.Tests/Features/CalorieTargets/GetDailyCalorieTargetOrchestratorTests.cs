using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NutritionService.Common.CurrentUser;
using NutritionService.Common.Integrations.FitnessProfile;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.CalorieTargets.Orchestrators;
using NutritionService.Features.CalorieTargets.Policies;
using NutritionService.Features.NutritionPreferences.Queries;
using NutritionService.Repositories;
using NutritionService.Tests.Features.NutritionPreferences;
using Xunit;

namespace NutritionService.Tests.Features.CalorieTargets;

public sealed class GetDailyCalorieTargetOrchestratorTests
{
    [Fact]
    public async Task Handle_WhenGoalNotSet_ReturnsUnavailableNutritionGoalNotSet()
    {
        var tdeeClient = new StubFitnessProfileClient(new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.Available,
            TdeeKcal: 2500m,
            CalculatedAtUtc: DateTime.UtcNow,
            Guidance: null));

        var mediator = BuildMediator(
            new InMemoryNutritionPreferenceRepository(),
            "user-1",
            tdeeClient);

        var response = await mediator.Send(new GetDailyCalorieTargetRequest());

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(CalorieTargetStatus.Unavailable, response.Data.Status);
        Assert.Equal(CalorieTargetUnavailableReason.NutritionGoalNotSet, response.Data.UnavailableReason);
        Assert.Null(response.Data.EstimatedDailyCaloriesKcal);
        Assert.False(tdeeClient.WasCalled);
    }

    [Theory]
    [InlineData(FitnessProfileTdeeStatus.ProfileIncomplete, CalorieTargetUnavailableReason.ProfileIncomplete)]
    [InlineData(FitnessProfileTdeeStatus.Outdated, CalorieTargetUnavailableReason.TdeeOutdated)]
    [InlineData(FitnessProfileTdeeStatus.ServiceUnavailable, CalorieTargetUnavailableReason.FitnessProfileServiceUnavailable)]
    public async Task Handle_WhenTdeeUnavailableOrStale_ReturnsExplicitUnavailableState(
        FitnessProfileTdeeStatus clientStatus,
        CalorieTargetUnavailableReason expectedReason)
    {
        var repo = new InMemoryNutritionPreferenceRepository();
        repo.Add(new NutritionPreference
        {
            UserId = "user-1",
            Goal = NutritionGoal.Maintain,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });

        var tdeeClient = new StubFitnessProfileClient(new FitnessProfileTdeeResultDto(
            clientStatus,
            TdeeKcal: null,
            CalculatedAtUtc: null,
            Guidance: "Please complete or update your Fitness Profile."));

        var mediator = BuildMediator(repo, "user-1", tdeeClient);

        var response = await mediator.Send(new GetDailyCalorieTargetRequest());

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(CalorieTargetStatus.Unavailable, response.Data.Status);
        Assert.Equal(expectedReason, response.Data.UnavailableReason);
        Assert.Null(response.Data.EstimatedDailyCaloriesKcal);
        Assert.Equal("Please complete or update your Fitness Profile.", response.Data.ActionGuidance);
    }

    [Fact]
    public async Task Handle_WhenGoalAndTdeeAvailable_ReturnsEstimatedTargetAndUpdatesWhenInputsChange()
    {
        var repo = new InMemoryNutritionPreferenceRepository();
        var preference = new NutritionPreference
        {
            UserId = "user-1",
            Goal = NutritionGoal.GradualLoss,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        repo.Add(preference);

        var calculatedAt = DateTime.UtcNow;
        var tdeeClient = new StubFitnessProfileClient(new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.Available,
            TdeeKcal: 2600m,
            CalculatedAtUtc: calculatedAt,
            Guidance: null));

        var mediator = BuildMediator(repo, "user-1", tdeeClient);

        // First call: GradualLoss with TDEE 2600 => 2300 kcal
        var first = await mediator.Send(new GetDailyCalorieTargetRequest());
        Assert.True(first.Success);
        Assert.NotNull(first.Data);
        Assert.Equal(CalorieTargetStatus.Estimated, first.Data.Status);
        Assert.Equal(CalorieTargetUnavailableReason.None, first.Data.UnavailableReason);
        Assert.Equal(2300, first.Data.EstimatedDailyCaloriesKcal);
        Assert.Equal(-300, first.Data.AdjustmentKcal);
        Assert.Equal("kcal/day", first.Data.Unit);
        Assert.True(first.Data.IsGeneralEstimate);

        // AC 04: Changing weight/activity (TDEE) or nutrition goal changes the next returned estimate
        preference.Goal = NutritionGoal.GradualGain;
        tdeeClient.NextResult = new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.Available,
            TdeeKcal: 2800m,
            CalculatedAtUtc: calculatedAt.AddMinutes(5),
            Guidance: null);

        var second = await mediator.Send(new GetDailyCalorieTargetRequest());
        Assert.True(second.Success);
        Assert.NotNull(second.Data);
        Assert.Equal(NutritionGoal.GradualGain, second.Data.Goal);
        Assert.Equal(3100, second.Data.EstimatedDailyCaloriesKcal);
        Assert.Equal(300, second.Data.AdjustmentKcal);
    }

    [Fact]
    public async Task Handle_WhenGradualLossBaselineBelowMinimumSafeCalories_ReturnsUnavailableBelowMinimumSafeCalories()
    {
        var repo = new InMemoryNutritionPreferenceRepository();
        repo.Add(new NutritionPreference
        {
            UserId = "user-1",
            Goal = NutritionGoal.GradualLoss,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });

        var tdeeClient = new StubFitnessProfileClient(new FitnessProfileTdeeResultDto(
            FitnessProfileTdeeStatus.Available,
            TdeeKcal: 1100m,
            CalculatedAtUtc: DateTime.UtcNow,
            Guidance: null));

        var mediator = BuildMediator(repo, "user-1", tdeeClient);

        var response = await mediator.Send(new GetDailyCalorieTargetRequest());

        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(CalorieTargetStatus.Unavailable, response.Data.Status);
        Assert.Equal(CalorieTargetUnavailableReason.BelowMinimumSafeCalories, response.Data.UnavailableReason);
        Assert.Null(response.Data.EstimatedDailyCaloriesKcal);
        Assert.Null(response.Data.AdjustmentKcal);
        Assert.False(string.IsNullOrWhiteSpace(response.Data.ActionGuidance));
        Assert.False(string.IsNullOrWhiteSpace(response.Data.Disclaimer));
    }

    private static IMediator BuildMediator(
        INutritionPreferenceRepository repository,
        string userId,
        IFitnessProfileClient fitnessProfileClient)
    {
        var services = new ServiceCollection();

        services.AddSingleton(repository);
        services.AddSingleton<ICurrentUserService>(new FakeCurrentUserService(userId));
        services.AddSingleton(fitnessProfileClient);
        services.AddSingleton(Options.Create(new CalorieTargetPolicyOptions()));
        services.AddSingleton<ICalorieTargetPolicy, CalorieTargetPolicy>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(GetMyNutritionPreferenceQuery).Assembly);
        });

        return services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    private sealed class StubFitnessProfileClient(FitnessProfileTdeeResultDto initialResult)
        : IFitnessProfileClient
    {
        public FitnessProfileTdeeResultDto NextResult { get; set; } = initialResult;

        public bool WasCalled { get; private set; }

        public Task<FitnessProfileTdeeResultDto> GetCurrentTdeeAsync(CancellationToken cancellationToken)
        {
            WasCalled = true;
            return Task.FromResult(NextResult);
        }
    }
}
