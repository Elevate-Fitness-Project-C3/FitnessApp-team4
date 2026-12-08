using MediatR;

namespace FitnessProfileService.Features.Profile.GetMyProfile;

public sealed record GetMyProfileQuery : IRequest<FitnessProfileDto>;
