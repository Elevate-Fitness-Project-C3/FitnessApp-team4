using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrainingService.Application.Common.Interfaces;
using TrainingService.Infrastructure.Common.DetectorsDetectors;
using TrainingService.Infrastructure.Integrations.FitnessProfile;
using TrainingService.Infrastructure.Persistence;

namespace TrainingService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<TrainingDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUniqueConstraintViolationDetector, SqlServerUniqueConstraintViolationDetector>();
        services.AddScoped<IWorkoutSessionLock, WorkoutSessionLock>();
        services.AddScoped<IProgramLifecycleLock, ProgramLifecycleLock>();
        
        services.AddTransient<CurrentUserTokenHandler>();

        services.AddHttpClient<IFitnessProfileClient, FitnessProfileClient>(client =>
            {
                var baseUrl = configuration["Services:FitnessProfile:BaseUrl"];

                if (string.IsNullOrWhiteSpace(baseUrl))
                    throw new InvalidOperationException(
                        "FitnessProfileService BaseUrl is not configured.");

                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
            })
            .AddHttpMessageHandler<CurrentUserTokenHandler>();

        return services;
    }
}