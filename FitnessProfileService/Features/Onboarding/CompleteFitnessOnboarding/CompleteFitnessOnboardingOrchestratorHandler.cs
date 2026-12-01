using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.Onboarding.AddInitialBodyMeasurement;
using FitnessProfileService.Features.Onboarding.CreateFitnessProfile;
using FitnessProfileService.Features.Onboarding.MarkFitnessProfileOnboardingComplete;
using MediatR;

namespace FitnessProfileService.Features.Onboarding.CompleteFitnessOnboarding;

public sealed class CompleteFitnessOnboardingOrchestratorHandler : IRequestHandler<CompleteFitnessOnboardingCommand>
{

    private readonly ISender _sender;

    private readonly IUnitOfWork _unitOfWork;

    public CompleteFitnessOnboardingOrchestratorHandler(
        ISender sender,
        IUnitOfWork unitOfWork)
    {
        _sender = sender;

        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CompleteFitnessOnboardingCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.ExecuteAsync(async () =>
        {

            var fitnessProfileId = await _sender.Send(
                new CreateFitnessProfileCommand(
                    request.DateOfBirth,
                    request.Gender,
                    request.FitnessGoal,
                    request.PhysicalActivityLevel),
                cancellationToken);


            await _unitOfWork.SaveChangesAsync(cancellationToken);


            await _sender.Send(
                new AddInitialBodyMeasurementCommand(
                    fitnessProfileId,
                    request.HeightCm,
                    request.WeightKg),
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _sender.Send(
                new MarkFitnessProfileOnboardingCompleteCommand(
                    fitnessProfileId),
                cancellationToken);

        }, cancellationToken);
    }
}
