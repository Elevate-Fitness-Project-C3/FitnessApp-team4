using TrainingService.Application.Common.Dtos;
using TrainingService.Application.Common.Enums;
using TrainingService.Application.Programs.Queries.GetRecommendedPrograms;
using TrainingService.Domain.Programs;
using TrainingService.Domain.Programs.Enums;
using TrainingService.Tests.Helpers;
using Xunit;

namespace TrainingService.Tests.Unit;

[Trait("Category", "Unit")]
public sealed class ProgramCompatibilityEvaluatorTests
{
    private readonly ProgramCompatibilityEvaluator _evaluator = new();

    [Fact]
    public void ExactGoal_SameLevel_MatchingDays_IsCompatibleWithNoConcerns()
    {
        var program = TestProgramFactory.Create(
            goal: ProgramGoal.WeightLoss,
            level: ProgramLevel.Intermediate,
            daysPerWeek: 4);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [program],
            FitnessProfileGoal.LoseWeight,
            FitnessProfileExperienceLevel.Intermediate,
            availableDaysPerWeek: 4);

        Assert.Single(compatible);
        Assert.Empty(alternatives);
        Assert.Equal(program.Id, compatible[0].Id);
        Assert.True(compatible[0].IsCompatible);
        Assert.Empty(compatible[0].Concerns);
    }

    [Fact]
    public void DifferentGoal_ReturnsAlternativeWithDifferentGoalConcern()
    {
        var program = TestProgramFactory.Create(
            goal: ProgramGoal.WeightGain,
            level: ProgramLevel.Intermediate,
            daysPerWeek: 4);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [program],
            FitnessProfileGoal.LoseWeight,
            FitnessProfileExperienceLevel.Intermediate,
            availableDaysPerWeek: 4);

        Assert.Empty(compatible);
        Assert.Single(alternatives);
        Assert.False(alternatives[0].IsCompatible);
        var concern = Assert.Single(alternatives[0].Concerns);
        Assert.Equal(CompatibilityConcernType.DifferentGoal, concern.Type);
        Assert.Equal(ProgramCompatibilityEvaluator.DifferentGoalMessage, concern.Message);
    }

    [Fact]
    public void HigherExperienceLevel_ReturnsAlternativeWithHigherExperienceLevelConcern()
    {
        var program = TestProgramFactory.Create(
            goal: ProgramGoal.Fitness,
            level: ProgramLevel.Advanced,
            daysPerWeek: 3);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [program],
            FitnessProfileGoal.GetFitter,
            FitnessProfileExperienceLevel.Beginner,
            availableDaysPerWeek: 4);

        Assert.Empty(compatible);
        Assert.Single(alternatives);
        var concern = Assert.Single(alternatives[0].Concerns);
        Assert.Equal(CompatibilityConcernType.HigherExperienceLevel, concern.Type);
        Assert.Equal(ProgramCompatibilityEvaluator.HigherExperienceLevelMessage, concern.Message);
    }

    [Fact]
    public void LowerExperienceLevel_IsCompatible_AndRankedAfterExactLevel()
    {
        var beginner = TestProgramFactory.Create(
            goal: ProgramGoal.Fitness,
            level: ProgramLevel.Beginner,
            daysPerWeek: 4);
        var intermediate = TestProgramFactory.Create(
            goal: ProgramGoal.Fitness,
            level: ProgramLevel.Intermediate,
            daysPerWeek: 4);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [beginner, intermediate],
            FitnessProfileGoal.GetFitter,
            FitnessProfileExperienceLevel.Intermediate,
            availableDaysPerWeek: 4);

        Assert.Empty(alternatives);
        Assert.Equal([intermediate.Id, beginner.Id], compatible.Select(p => p.Id).ToArray());
    }

    [Fact]
    public void MoreTrainingDays_ReturnsAlternativeWithMoreTrainingDaysConcern()
    {
        var program = TestProgramFactory.Create(
            goal: ProgramGoal.WeightLoss,
            level: ProgramLevel.Beginner,
            daysPerWeek: 5);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [program],
            FitnessProfileGoal.LoseWeight,
            FitnessProfileExperienceLevel.Beginner,
            availableDaysPerWeek: 3);

        Assert.Empty(compatible);
        Assert.Single(alternatives);
        var concern = Assert.Single(alternatives[0].Concerns);
        Assert.Equal(CompatibilityConcernType.MoreTrainingDays, concern.Type);
        Assert.Equal(ProgramCompatibilityEvaluator.MoreTrainingDaysMessage, concern.Message);
    }

    [Fact]
    public void MultipleCompatibilityConcerns_ReturnsAllThreeConcerns()
    {
        var program = TestProgramFactory.Create(
            goal: ProgramGoal.WeightGain,
            level: ProgramLevel.Advanced,
            daysPerWeek: 6);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [program],
            FitnessProfileGoal.LoseWeight,
            FitnessProfileExperienceLevel.Beginner,
            availableDaysPerWeek: 3);

        Assert.Empty(compatible);
        Assert.Single(alternatives);
        Assert.Equal(
            [
                CompatibilityConcernType.DifferentGoal,
                CompatibilityConcernType.HigherExperienceLevel,
                CompatibilityConcernType.MoreTrainingDays
            ],
            alternatives[0].Concerns.Select(c => c.Type).ToArray());
    }

    [Fact]
    public void CompatiblePrograms_AreSeparatedAndPrioritizeCloserDaysWithoutExceeding()
    {
        var exactDays = TestProgramFactory.Create(goal: ProgramGoal.WeightLoss, level: ProgramLevel.Intermediate, daysPerWeek: 4);
        var threeDays = TestProgramFactory.Create(goal: ProgramGoal.WeightLoss, level: ProgramLevel.Intermediate, daysPerWeek: 3);
        var twoDays = TestProgramFactory.Create(goal: ProgramGoal.WeightLoss, level: ProgramLevel.Intermediate, daysPerWeek: 2);
        var alternative = TestProgramFactory.Create(goal: ProgramGoal.WeightLoss, level: ProgramLevel.Intermediate, daysPerWeek: 5);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [twoDays, alternative, threeDays, exactDays],
            FitnessProfileGoal.LoseWeight,
            FitnessProfileExperienceLevel.Intermediate,
            availableDaysPerWeek: 4);

        Assert.Equal([exactDays.Id, threeDays.Id, twoDays.Id], compatible.Select(p => p.Id).ToArray());
        Assert.Equal([alternative.Id], alternatives.Select(p => p.Id).ToArray());
    }

    [Fact]
    public void Alternatives_WithFewerConcernsAndSmallerMismatches_AreRankedFirst()
    {
        var threeConcerns = TestProgramFactory.Create(goal: ProgramGoal.WeightGain, level: ProgramLevel.Advanced, daysPerWeek: 6);
        var twoConcerns = TestProgramFactory.Create(goal: ProgramGoal.WeightGain, level: ProgramLevel.Intermediate, daysPerWeek: 4);
        var oneConcernLargeGap = TestProgramFactory.Create(goal: ProgramGoal.WeightLoss, level: ProgramLevel.Beginner, daysPerWeek: 6);
        var oneConcernSmallGap = TestProgramFactory.Create(goal: ProgramGoal.WeightLoss, level: ProgramLevel.Beginner, daysPerWeek: 4);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [threeConcerns, oneConcernLargeGap, twoConcerns, oneConcernSmallGap],
            FitnessProfileGoal.LoseWeight,
            FitnessProfileExperienceLevel.Beginner,
            availableDaysPerWeek: 3);

        Assert.Empty(compatible);
        Assert.Equal(
            [oneConcernSmallGap.Id, oneConcernLargeGap.Id, twoConcerns.Id, threeConcerns.Id],
            alternatives.Select(p => p.Id).ToArray());
    }

    [Fact]
    public void DraftArchivedAndDeletedPrograms_AreExcluded()
    {
        var published = TestProgramFactory.Create(status: ProgramStatus.Published);
        var draft = TestProgramFactory.Create(status: ProgramStatus.Draft);
        var archived = TestProgramFactory.Create(status: ProgramStatus.Archived);
        var deleted = TestProgramFactory.Create(status: ProgramStatus.Published, isDeleted: true);

        var (compatible, alternatives) = _evaluator.EvaluateAndRank(
            [published, draft, archived, deleted],
            FitnessProfileGoal.LoseWeight,
            FitnessProfileExperienceLevel.Intermediate,
            availableDaysPerWeek: 4);

        Assert.Single(compatible);
        Assert.Equal(published.Id, compatible[0].Id);
        Assert.Empty(alternatives);
    }

    [Fact]
    public void Equipment_DoesNotAppearInAnyRecommendationContractOrConcern()
    {
        var programProperties = typeof(Program).GetProperties().Select(p => p.Name);
        var profileProperties = typeof(FitnessProfileDto).GetProperties().Select(p => p.Name);
        var dtoProperties = typeof(RecommendedProgramDto).GetProperties().Select(p => p.Name);
        var concernNames = Enum.GetNames<CompatibilityConcernType>();

        Assert.DoesNotContain(programProperties, name => name.Contains("Equipment", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(profileProperties, name => name.Contains("Equipment", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(dtoProperties, name => name.Contains("Equipment", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(concernNames, name => name.Contains("Equipment", StringComparison.OrdinalIgnoreCase));
    }
}
