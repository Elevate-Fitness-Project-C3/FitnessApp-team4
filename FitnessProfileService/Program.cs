using FitnessProfileService.Behaviors;
using FitnessProfileService.Common.CurrentUser;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Extensions;
using FitnessProfileService.Extensions.ExceptionHandling;
using FitnessProfileService.Features.BodyMeasurements;
using FitnessProfileService.Features.EnergyAssessment;
using FitnessProfileService.Features.Onboarding;
using FitnessProfileService.Features.Profile;
using FitnessProfileService.Features.Recommendations;
using FitnessProfileService.Features.TrainingPreferences;
using FitnessProfileService.Infrastructure.Repositories;
using FitnessProfileService.Persistence;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

builder.Services.AddDbContext<FitnessProfileDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);

    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddJwtAuthentication();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter(allowIntegerValues: false));
});

var app = builder.Build();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapOnboardingEndpoints();

app.MapRecommendationEndpoints();

app.MapTrainingPreferencesEndpoints();

app.MapBodyMeasurementsEndpoints();

app.MapProfileEndpoints();

app.MapEnergyAssessmentEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapOpenApi();

}

app.Run();