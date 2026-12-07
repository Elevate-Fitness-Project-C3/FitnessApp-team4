using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NutritionService.Data;

namespace NutritionService.Common.Extensions;

// Grouped here instead of Program.cs purely to keep Program.cs clean and organized.
public static class DatabaseMigrationExtensions
{
    private static readonly HashSet<int> TransientStartupErrors =
        [-2, 2, 53, 64, 233, 10053, 10054, 10060, 10061, 17142];

    private const int MaxAttempts = 10;

    /// <summary>
    /// Automatically applies pending EF Core migrations (including starter meal seed data)
    /// when starting in Development so a fresh SQL Server database is immediately ready.
    /// Production environments continue using explicit deployment migrations.
    /// </summary>
    public static async Task ApplyDevelopmentMigrationsAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        var cancellationToken = app.Lifetime.ApplicationStopping;

        for (var attempt = 1; ; attempt++)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<NutritionDbContext>();

            if (string.IsNullOrWhiteSpace(dbContext.Database.GetConnectionString()))
            {
                app.Logger.LogWarning("Skipping automatic Development migration because ConnectionStrings:DefaultConnection is empty.");
                return;
            }

            try
            {
                await dbContext.Database.MigrateAsync(cancellationToken);
                app.Logger.LogInformation("NutritionDb migrations are up to date.");
                return;
            }
            catch (SqlException ex) when (
                attempt < MaxAttempts &&
                ex.Errors.Cast<SqlError>().Any(e => TransientStartupErrors.Contains(e.Number)))
            {
                app.Logger.LogWarning(
                    ex,
                    "SQL Server is not ready yet for NutritionDb migrations (attempt {Attempt}/{MaxAttempts}). Retrying...",
                    attempt,
                    MaxAttempts);

                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            }
        }
    }
}
