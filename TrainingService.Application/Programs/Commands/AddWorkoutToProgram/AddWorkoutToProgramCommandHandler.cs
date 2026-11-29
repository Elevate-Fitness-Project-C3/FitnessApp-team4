using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Domain.Programs;

namespace TrainingService.Application.Programs.Commands.AddWorkoutToProgram;

public sealed class AddWorkoutToProgramCommandHandler
    : IRequestHandler<AddWorkoutToProgramCommand, Result<Guid>>
{
    private readonly IGenericRepository<ProgramWorkout> _programWorkoutRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddWorkoutToProgramCommandHandler(
        IGenericRepository<ProgramWorkout> programWorkoutRepository,
        IUnitOfWork unitOfWork)
    {
        _programWorkoutRepository = programWorkoutRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        AddWorkoutToProgramCommand request,
        CancellationToken cancellationToken)
    {
        var slotExists = await _programWorkoutRepository
            .Get(pw =>
                pw.ProgramId == request.ProgramId &&
                pw.WeekNumber == request.WeekNumber &&
                pw.DayNumber == request.DayNumber)
            .AnyAsync(cancellationToken);

        if (slotExists)
        {
            return Result<Guid>.Conflict("A workout is already assigned to this slot.");
        }

        var programWorkout = new ProgramWorkout(
            request.ProgramId,
            request.WorkoutId,
            request.DayNumber,
            request.WeekNumber)
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow
        };

        await _programWorkoutRepository.AddAsync(programWorkout);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Created(programWorkout.Id);
    }
}
