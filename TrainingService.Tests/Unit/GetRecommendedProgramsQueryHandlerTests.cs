using System.Net;
using System.Text.Json;
using Ardalis.Result;
using Microsoft.Extensions.Logging.Abstractions;
using TrainingService.Application.Common.Dtos;
using TrainingService.Application.Common.Enums;
using TrainingService.Application.Common.Exceptions;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Application.Programs.Queries.GetRecommendedPrograms;
using TrainingService.Domain.Programs;
using TrainingService.Domain.Programs.Enums;
using TrainingService.Tests.Helpers;
using Xunit;

namespace TrainingService.Tests.Unit;

[Trait("Category", "Unit")]
public sealed class GetRecommendedProgramsQueryHandlerTests
{
    private readonly ProgramCompatibilityEvaluator _evaluator = new();

    [Fact]
    public async Task Handle_ExcludesDraftArchivedAndDeletedPrograms_AndDoesNotAutoAssign()
    {
        var publishedCompatible = TestProgramFactory.Create(
            goal: ProgramGoal.WeightLoss,
            level: ProgramLevel.Intermediate,
            daysPerWeek: 4,
            status: ProgramStatus.Published);
        var publishedAlternative = TestProgramFactory.Create(
            goal: ProgramGoal.WeightGain,
            level: ProgramLevel.Intermediate,
            daysPerWeek: 4,
            status: ProgramStatus.Published);
        var draft = TestProgramFactory.Create(status: ProgramStatus.Draft);
        var archived = TestProgramFactory.Create(status: ProgramStatus.Archived);
        var deleted = TestProgramFactory.Create(status: ProgramStatus.Published, isDeleted: true);

        var repository = new FakeGenericRepository<Program>([
            publishedCompatible,
            publishedAlternative,
            draft,
            archived,
            deleted
        ]);

        var client = new StubFitnessProfileClient(_ => Task.FromResult<FitnessProfileDto?>(
            new FitnessProfileDto(
                RecommendationProfileStatus.Ready,
                FitnessProfileGoal.LoseWeight,
                FitnessProfileExperienceLevel.Intermediate,
                4)));

        var handler = CreateHandler(repository, client);

        var result = await handler.Handle(new GetRecommendedProgramsQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ProgramRecommendationsResponse.ReadyStatus, result.Value.Status);
        Assert.Single(result.Value.CompatiblePrograms);
        Assert.Equal(publishedCompatible.Id, result.Value.CompatiblePrograms[0].Id);
        Assert.Single(result.Value.AlternativePrograms);
        Assert.Equal(publishedAlternative.Id, result.Value.AlternativePrograms[0].Id);
        Assert.False(repository.WriteAttempted);
    }

    [Fact]
    public async Task Handle_OnboardingIncomplete_ReturnsProfileIncompleteWithNoMatches()
    {
        var repository = new FakeGenericRepository<Program>([TestProgramFactory.Create()]);
        var client = new StubFitnessProfileClient(_ => Task.FromResult<FitnessProfileDto?>(
            new FitnessProfileDto(
                RecommendationProfileStatus.OnboardingIncomplete,
                null,
                null,
                null)));

        var handler = CreateHandler(repository, client);

        var result = await handler.Handle(new GetRecommendedProgramsQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ProgramRecommendationsResponse.ProfileIncompleteStatus, result.Value.Status);
        Assert.Contains("PrimaryGoal", result.Value.MissingFields);
        Assert.Contains("TrainingExperienceLevel", result.Value.MissingFields);
        Assert.Contains("AvailableDaysPerWeek", result.Value.MissingFields);
        Assert.Empty(result.Value.CompatiblePrograms);
        Assert.Empty(result.Value.AlternativePrograms);
    }

    [Fact]
    public async Task Handle_PreferencesIncomplete_ReturnsMissingFieldsAndNoMatches()
    {
        var repository = new FakeGenericRepository<Program>([TestProgramFactory.Create()]);
        var client = new StubFitnessProfileClient(_ => Task.FromResult<FitnessProfileDto?>(
            new FitnessProfileDto(
                RecommendationProfileStatus.PreferencesIncomplete,
                FitnessProfileGoal.LoseWeight,
                null,
                null)));

        var handler = CreateHandler(repository, client);

        var result = await handler.Handle(new GetRecommendedProgramsQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ProgramRecommendationsResponse.ProfileIncompleteStatus, result.Value.Status);
        Assert.DoesNotContain("PrimaryGoal", result.Value.MissingFields);
        Assert.Contains("TrainingExperienceLevel", result.Value.MissingFields);
        Assert.Contains("AvailableDaysPerWeek", result.Value.MissingFields);
        Assert.Empty(result.Value.CompatiblePrograms);
        Assert.Empty(result.Value.AlternativePrograms);
    }

    [Theory]
    [InlineData("timeout")]
    [InlineData("circuit")]
    [InlineData("http503")]
    [InlineData("json")]
    public async Task Handle_ProfileServiceFailure_ReturnsUnavailableNotProfileIncomplete(string failureMode)
    {
        var repository = new FakeGenericRepository<Program>([TestProgramFactory.Create()]);
        var client = new StubFitnessProfileClient(_ => failureMode switch
        {
            "timeout" => throw new ExternalServiceTimeoutException("Timed out"),
            "circuit" => throw new ExternalServiceUnavailableException("Circuit open"),
            "http503" => throw new HttpRequestException("Downstream 503", null, HttpStatusCode.ServiceUnavailable),
            "json" => throw new JsonException("Malformed"),
            _ => throw new InvalidOperationException()
        });

        var handler = CreateHandler(repository, client);

        var result = await handler.Handle(new GetRecommendedProgramsQuery(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.Unavailable, result.Status);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task Handle_ProfileServiceUnauthorized_ReturnsUnauthorized()
    {
        var repository = new FakeGenericRepository<Program>([]);
        var client = new StubFitnessProfileClient(_ =>
            throw new HttpRequestException("Unauthorized", null, HttpStatusCode.Unauthorized));

        var handler = CreateHandler(repository, client);

        var result = await handler.Handle(new GetRecommendedProgramsQuery(), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.Unauthorized, result.Status);
    }

    [Fact]
    public async Task Handle_NoPublishedPrograms_ReturnsEmptyReadyResult()
    {
        var repository = new FakeGenericRepository<Program>([
            TestProgramFactory.Create(status: ProgramStatus.Draft),
            TestProgramFactory.Create(status: ProgramStatus.Archived)
        ]);
        var client = new StubFitnessProfileClient(_ => Task.FromResult<FitnessProfileDto?>(
            new FitnessProfileDto(
                RecommendationProfileStatus.Ready,
                FitnessProfileGoal.GetFitter,
                FitnessProfileExperienceLevel.Beginner,
                3)));

        var handler = CreateHandler(repository, client);

        var result = await handler.Handle(new GetRecommendedProgramsQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ProgramRecommendationsResponse.ReadyStatus, result.Value.Status);
        Assert.Empty(result.Value.CompatiblePrograms);
        Assert.Empty(result.Value.AlternativePrograms);
    }

    [Fact]
    public async Task Handle_NoCompatiblePrograms_ReturnsAlternativesOnly()
    {
        var alternative = TestProgramFactory.Create(
            goal: ProgramGoal.WeightGain,
            level: ProgramLevel.Advanced,
            daysPerWeek: 6,
            status: ProgramStatus.Published);

        var repository = new FakeGenericRepository<Program>([alternative]);
        var client = new StubFitnessProfileClient(_ => Task.FromResult<FitnessProfileDto?>(
            new FitnessProfileDto(
                RecommendationProfileStatus.Ready,
                FitnessProfileGoal.LoseWeight,
                FitnessProfileExperienceLevel.Beginner,
                3)));

        var handler = CreateHandler(repository, client);

        var result = await handler.Handle(new GetRecommendedProgramsQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ProgramRecommendationsResponse.ReadyStatus, result.Value.Status);
        Assert.Empty(result.Value.CompatiblePrograms);
        Assert.Single(result.Value.AlternativePrograms);
        Assert.Equal(alternative.Id, result.Value.AlternativePrograms[0].Id);
    }

    private GetRecommendedProgramsQueryHandler CreateHandler(
        IGenericRepository<Program> repository,
        IFitnessProfileClient profileClient) =>
        new(
            new FakeCurrentUser(Guid.NewGuid()),
            profileClient,
            repository,
            _evaluator,
            NullLogger<GetRecommendedProgramsQueryHandler>.Instance);

    private sealed class StubFitnessProfileClient(
        Func<CancellationToken, Task<FitnessProfileDto?>> callback) : IFitnessProfileClient
    {
        public Task<FitnessProfileDto?> GetMyFitnessProfileAsync(CancellationToken cancellationToken = default) =>
            callback(cancellationToken);
    }
}
