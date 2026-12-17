using System.Text.Json.Serialization;
using TrainingService.Domain.Programs.Enums;

namespace TrainingService.Application.Programs.Queries.GetRecommendedPrograms;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CompatibilityConcernType
{
    DifferentGoal,
    HigherExperienceLevel,
    MoreTrainingDays
}

public sealed record CompatibilityConcernDto(
    CompatibilityConcernType Type,
    string Message
);

public sealed record RecommendedProgramDto(
    Guid Id,
    ProgramGoal Goal,
    ProgramLevel Level,
    int DurationWeeks,
    int DaysPerWeek,
    AccessTier AccessTier,
    string Description,
    ProgramStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    bool IsCompatible,
    IReadOnlyList<CompatibilityConcernDto> Concerns
);

public sealed record ProgramRecommendationsResponse(
    string Status,
    string? Message,
    IReadOnlyList<string> MissingFields,
    IReadOnlyList<RecommendedProgramDto> CompatiblePrograms,
    IReadOnlyList<RecommendedProgramDto> AlternativePrograms
)
{
    public const string ReadyStatus = "Ready";
    public const string ProfileIncompleteStatus = "ProfileIncomplete";

    public static ProgramRecommendationsResponse ProfileIncomplete(
        IReadOnlyList<string> missingFields,
        string message = "Complete your training profile to see personalized programs.") =>
        new(
            ProfileIncompleteStatus,
            message,
            missingFields,
            [],
            []);

    public static ProgramRecommendationsResponse Ready(
        IReadOnlyList<RecommendedProgramDto> compatiblePrograms,
        IReadOnlyList<RecommendedProgramDto> alternativePrograms,
        string? message = null) =>
        new(
            ReadyStatus,
            message,
            [],
            compatiblePrograms,
            alternativePrograms);
}
