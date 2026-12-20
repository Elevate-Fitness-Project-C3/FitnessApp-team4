using Microsoft.Extensions.DependencyInjection;
using TrainingService.Application.Programs.Queries.GetRecommendedPrograms;

namespace TrainingService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddScoped<IProgramCompatibilityEvaluator, ProgramCompatibilityEvaluator>();

        return services;
    }
}
