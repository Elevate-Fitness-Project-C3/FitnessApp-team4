using MediatR;
using NutritionService.Common.CurrentUser;
using NutritionService.Common.Responses;
using NutritionService.Repositories;
using NutritionService.Features.NutritionPreferences.Dtos;

namespace NutritionService.Features.NutritionPreferences.Queries;

public sealed record GetMyNutritionPreferenceQuery
    : IRequest<RequestResponse<GetMyNutritionPreferenceDto>>;

public sealed class GetMyNutritionPreferenceQueryHandler(
    INutritionPreferenceRepository repository,
    ICurrentUserService currentUserService)
    : IRequestHandler<GetMyNutritionPreferenceQuery, RequestResponse<GetMyNutritionPreferenceDto>>
{
    public const string MissingPreferencePrompt =
        "No nutrition goal has been set yet. Please choose Maintain, GradualLoss, or GradualGain.";

    public async Task<RequestResponse<GetMyNutritionPreferenceDto>> Handle(
        GetMyNutritionPreferenceQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        var preference = await repository.GetByUserIdAsync(userId, cancellationToken);

        if (preference is null)
        {
            var emptyDto = new GetMyNutritionPreferenceDto(
                HasPreference: false,
                Goal: null,
                UpdatedAtUtc: null,
                Prompt: MissingPreferencePrompt);

            return RequestResponse<GetMyNutritionPreferenceDto>.Ok(emptyDto, MissingPreferencePrompt);
        }

        var dto = new GetMyNutritionPreferenceDto(
            HasPreference: true,
            Goal: preference.Goal,
            UpdatedAtUtc: preference.UpdatedAtUtc,
            Prompt: null);

        return RequestResponse<GetMyNutritionPreferenceDto>.Ok(dto, "Nutrition preference retrieved successfully.");
    }
}
