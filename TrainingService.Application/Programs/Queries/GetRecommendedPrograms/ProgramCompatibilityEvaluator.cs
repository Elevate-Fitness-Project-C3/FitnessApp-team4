using TrainingService.Application.Common.Enums;
using TrainingService.Domain.Programs;
using TrainingService.Domain.Programs.Enums;

namespace TrainingService.Application.Programs.Queries.GetRecommendedPrograms;

public interface IProgramCompatibilityEvaluator
{
    (IReadOnlyList<RecommendedProgramDto> CompatiblePrograms, IReadOnlyList<RecommendedProgramDto> AlternativePrograms)
        EvaluateAndRank(
            IEnumerable<Program> programs,
            FitnessProfileGoal primaryGoal,
            FitnessProfileExperienceLevel experienceLevel,
            int availableDaysPerWeek);
}

public sealed class ProgramCompatibilityEvaluator : IProgramCompatibilityEvaluator
{
    public const string DifferentGoalMessage =
        "This program focuses on a different training goal.";

    public const string HigherExperienceLevelMessage =
        "This program requires a higher experience level.";

    public const string MoreTrainingDaysMessage =
        "This program requires more training days per week than your current availability.";

    public (IReadOnlyList<RecommendedProgramDto> CompatiblePrograms, IReadOnlyList<RecommendedProgramDto> AlternativePrograms)
        EvaluateAndRank(
            IEnumerable<Program> programs,
            FitnessProfileGoal primaryGoal,
            FitnessProfileExperienceLevel experienceLevel,
            int availableDaysPerWeek)
    {
        ArgumentNullException.ThrowIfNull(programs);

        var mappedGoal = MapGoal(primaryGoal);
        var mappedLevel = MapExperienceLevel(experienceLevel);

        var evaluated = programs
            .Where(program => !program.IsDeleted && program.Status == ProgramStatus.Published)
            .Select(program => EvaluateProgram(program, mappedGoal, mappedLevel, availableDaysPerWeek))
            .ToList();

        var compatible = evaluated
            .Where(item => item.Concerns.Count == 0)
            .OrderBy(item => (int)mappedLevel - (int)item.Program.Level)
            .ThenBy(item => availableDaysPerWeek - item.Program.DaysPerWeek)
            .ThenByDescending(item => item.Program.CreatedAt)
            .ThenBy(item => item.Program.Id)
            .Select(ToDto)
            .ToList();

        var alternatives = evaluated
            .Where(item => item.Concerns.Count > 0)
            .OrderBy(item => item.Concerns.Count)
            .ThenBy(item => item.ExcessLevelGap)
            .ThenBy(item => item.ExcessDaysGap)
            .ThenBy(item => item.GoalMismatchRank)
            .ThenBy(item => item.LowerLevelGap)
            .ThenBy(item => item.UnusedDaysGap)
            .ThenByDescending(item => item.Program.CreatedAt)
            .ThenBy(item => item.Program.Id)
            .Select(ToDto)
            .ToList();

        return (compatible, alternatives);
    }

    internal static ProgramGoal? MapGoal(FitnessProfileGoal goal) =>
        goal switch
        {
            FitnessProfileGoal.LoseWeight => ProgramGoal.WeightLoss,
            FitnessProfileGoal.GainWeight => ProgramGoal.WeightGain,
            FitnessProfileGoal.GetFitter => ProgramGoal.Fitness,
            _ => null
        };

    internal static ProgramLevel MapExperienceLevel(FitnessProfileExperienceLevel level) =>
        level switch
        {
            FitnessProfileExperienceLevel.Beginner => ProgramLevel.Beginner,
            FitnessProfileExperienceLevel.Intermediate => ProgramLevel.Intermediate,
            FitnessProfileExperienceLevel.Advanced => ProgramLevel.Advanced,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Unsupported experience level.")
        };

    private static EvaluatedProgram EvaluateProgram(
        Program program,
        ProgramGoal? expectedGoal,
        ProgramLevel userLevel,
        int availableDaysPerWeek)
    {
        var concerns = new List<CompatibilityConcernDto>();

        var goalMatches = expectedGoal.HasValue && program.Goal == expectedGoal.Value;
        if (!goalMatches)
        {
            concerns.Add(new CompatibilityConcernDto(
                CompatibilityConcernType.DifferentGoal,
                DifferentGoalMessage));
        }

        if (program.Level > userLevel)
        {
            concerns.Add(new CompatibilityConcernDto(
                CompatibilityConcernType.HigherExperienceLevel,
                HigherExperienceLevelMessage));
        }

        if (program.DaysPerWeek > availableDaysPerWeek)
        {
            concerns.Add(new CompatibilityConcernDto(
                CompatibilityConcernType.MoreTrainingDays,
                MoreTrainingDaysMessage));
        }

        var levelDelta = (int)program.Level - (int)userLevel;
        var daysDelta = program.DaysPerWeek - availableDaysPerWeek;

        return new EvaluatedProgram(
            program,
            concerns,
            GoalMismatchRank: goalMatches ? 0 : 1,
            ExcessLevelGap: Math.Max(0, levelDelta),
            ExcessDaysGap: Math.Max(0, daysDelta),
            LowerLevelGap: Math.Max(0, -levelDelta),
            UnusedDaysGap: Math.Max(0, -daysDelta));
    }

    private static RecommendedProgramDto ToDto(EvaluatedProgram item) =>
        new(
            item.Program.Id,
            item.Program.Goal,
            item.Program.Level,
            item.Program.DurationWeeks,
            item.Program.DaysPerWeek,
            item.Program.AccessTier,
            item.Program.Description,
            item.Program.Status,
            item.Program.CreatedAt,
            item.Program.UpdatedAt,
            IsCompatible: item.Concerns.Count == 0,
            Concerns: item.Concerns);

    private sealed record EvaluatedProgram(
        Program Program,
        IReadOnlyList<CompatibilityConcernDto> Concerns,
        int GoalMismatchRank,
        int ExcessLevelGap,
        int ExcessDaysGap,
        int LowerLevelGap,
        int UnusedDaysGap);
}
