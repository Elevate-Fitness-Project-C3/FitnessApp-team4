using FluentValidation;
using NutritionService.Common.Responses;
using NutritionService.Entities;
using NutritionService.Enums;
using NutritionService.Features.Meals.Commands;
using NutritionService.Features.Meals.Queries;
using NutritionService.Features.Meals.Validation;
using NutritionService.Tests.Features.NutritionPreferences;
using Xunit;

namespace NutritionService.Tests.Features.Meals;

public sealed class MealCatalogHandlerTests
{
    private readonly InMemoryMealRepository _repository = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly IValidator<Meal> _entityValidator = new MealValidator();

    private Meal Seed(string name, MealType type, int calories, decimal protein, bool isActive = true)
    {
        var meal = new Meal { Name = name, MealType = type, Calories = calories, ProteinGrams = protein, IsActive = isActive };
        _repository.Add(meal);
        return meal;
    }

    // ---------- Create ----------

    [Fact]
    public async Task Create_ValidMeal_ReturnsMinimalIdAndCreatedTimestamp()
    {
        var handler = new CreateMealCommandHandler(_repository, _unitOfWork, _entityValidator);

        var response = await handler.Handle(
            new CreateMealCommand("  Oatmeal  ", MealType.Breakfast, 350, 10.5m),
            CancellationToken.None);

        Assert.True(response.Success);
        Assert.NotEqual(Guid.Empty, response.Data!.Id);
        Assert.NotEqual(default, response.Data.CreatedAtUtc);
        Assert.Single(_repository.All);
        Assert.Equal("Oatmeal", _repository.All[0].Name);
        Assert.True(_repository.All[0].IsActive);
    }

    [Fact]
    public async Task Create_DuplicateName_ReturnsConflict()
    {
        Seed("Oatmeal", MealType.Breakfast, 350, 10m);
        var handler = new CreateMealCommandHandler(_repository, _unitOfWork, _entityValidator);

        var response = await handler.Handle(
            new CreateMealCommand("oatmeal", MealType.Breakfast, 300, 8m),
            CancellationToken.None);

        Assert.False(response.Success);
        Assert.Equal(ErrorType.Conflict, response.ErrorType);
        Assert.Single(_repository.All);
    }

    // ---------- Update ----------

    [Fact]
    public async Task Update_ActiveMeal_ChangesFieldsAndKeepsId()
    {
        var meal = Seed("Oatmeal", MealType.Breakfast, 350, 10m);
        var handler = new UpdateMealCommandHandler(_repository, _unitOfWork, _entityValidator);

        var response = await handler.Handle(
            new UpdateMealCommand(meal.Id, "Oatmeal Deluxe", MealType.Snack, 400, 12m),
            CancellationToken.None);

        Assert.True(response.Success);
        Assert.Equal(meal.Id, response.Data!.Id);
        Assert.Equal("Oatmeal Deluxe", meal.Name);
        Assert.Equal(MealType.Snack, meal.MealType);
        Assert.Equal(400, meal.Calories);
    }

    [Fact]
    public async Task Update_MissingMeal_ReturnsNotFound()
    {
        var handler = new UpdateMealCommandHandler(_repository, _unitOfWork, _entityValidator);

        var response = await handler.Handle(
            new UpdateMealCommand(Guid.NewGuid(), "X", MealType.Lunch, 100, 1m),
            CancellationToken.None);

        Assert.False(response.Success);
        Assert.Equal(ErrorType.NotFound, response.ErrorType);
    }

    [Fact]
    public async Task Update_DeactivatedMeal_IsRejectedWithConflict()
    {
        var meal = Seed("Old Meal", MealType.Dinner, 500, 30m, isActive: false);
        var handler = new UpdateMealCommandHandler(_repository, _unitOfWork, _entityValidator);

        var response = await handler.Handle(
            new UpdateMealCommand(meal.Id, "Renamed", MealType.Dinner, 500, 30m),
            CancellationToken.None);

        Assert.False(response.Success);
        Assert.Equal(ErrorType.Conflict, response.ErrorType);
        Assert.Equal("Old Meal", meal.Name);
    }

    [Fact]
    public async Task Update_NameUsedByAnotherMeal_ReturnsConflict()
    {
        Seed("Oatmeal", MealType.Breakfast, 350, 10m);
        var other = Seed("Rice Bowl", MealType.Lunch, 500, 30m);
        var handler = new UpdateMealCommandHandler(_repository, _unitOfWork, _entityValidator);

        var response = await handler.Handle(
            new UpdateMealCommand(other.Id, "Oatmeal", MealType.Lunch, 500, 30m),
            CancellationToken.None);

        Assert.False(response.Success);
        Assert.Equal(ErrorType.Conflict, response.ErrorType);
    }

    [Fact]
    public async Task Update_KeepingSameName_IsAllowed()
    {
        var meal = Seed("Oatmeal", MealType.Breakfast, 350, 10m);
        var handler = new UpdateMealCommandHandler(_repository, _unitOfWork, _entityValidator);

        var response = await handler.Handle(
            new UpdateMealCommand(meal.Id, "Oatmeal", MealType.Breakfast, 360, 11m),
            CancellationToken.None);

        Assert.True(response.Success);
    }

    // ---------- Deactivate / Activate (soft delete) ----------

    [Fact]
    public async Task Deactivate_KeepsRowAndId_ButHidesMealFromDiscovery()
    {
        var meal = Seed("Oatmeal", MealType.Breakfast, 350, 10m);
        var originalId = meal.Id;
        var handler = new DeactivateMealCommandHandler(_repository, _unitOfWork);

        var response = await handler.Handle(new DeactivateMealCommand(meal.Id), CancellationToken.None);

        Assert.True(response.Success);
        Assert.False(response.Data!.IsActive);
        Assert.Single(_repository.All);
        Assert.Equal(originalId, _repository.All[0].Id);

        var browse = await new BrowseMealsQueryHandler(_repository)
            .Handle(new BrowseMealsQuery(null, null, null), CancellationToken.None);
        Assert.Empty(browse.Data!.Items);

        var byId = await new GetMealByIdQueryHandler(_repository)
            .Handle(new GetMealByIdQuery(originalId), CancellationToken.None);
        Assert.False(byId.Success);
        Assert.Equal(ErrorType.NotFound, byId.ErrorType);
    }

    [Fact]
    public async Task Deactivate_MissingMeal_ReturnsNotFound()
    {
        var handler = new DeactivateMealCommandHandler(_repository, _unitOfWork);

        var response = await handler.Handle(new DeactivateMealCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, response.ErrorType);
    }

    [Fact]
    public async Task Activate_DeactivatedMeal_ThenEditingIsAllowed()
    {
        var meal = Seed("Old Meal", MealType.Dinner, 500, 30m, isActive: false);

        var activate = await new ActivateMealCommandHandler(_repository, _unitOfWork)
            .Handle(new ActivateMealCommand(meal.Id), CancellationToken.None);
        Assert.True(activate.Success);
        Assert.True(meal.IsActive);

        var update = await new UpdateMealCommandHandler(_repository, _unitOfWork, _entityValidator)
            .Handle(new UpdateMealCommand(meal.Id, "New Name", MealType.Dinner, 520, 31m), CancellationToken.None);
        Assert.True(update.Success);
        Assert.Equal("New Name", meal.Name);
    }

    // ---------- Browse / GetById ----------

    [Fact]
    public async Task Browse_FiltersByTypeSearchAndMaxCalories_ActiveOnly()
    {
        Seed("Oatmeal", MealType.Breakfast, 350, 10m);
        Seed("Protein Pancakes", MealType.Breakfast, 420, 30m);
        Seed("Chicken Rice Bowl", MealType.Lunch, 550, 45m);
        Seed("Hidden Meal", MealType.Breakfast, 100, 5m, isActive: false);
        var handler = new BrowseMealsQueryHandler(_repository);

        var all = await handler.Handle(new BrowseMealsQuery(null, null, null), CancellationToken.None);
        Assert.Equal(3, all.Data!.TotalCount);

        var breakfast = await handler.Handle(new BrowseMealsQuery(MealType.Breakfast, null, null), CancellationToken.None);
        Assert.Equal(2, breakfast.Data!.TotalCount);

        var search = await handler.Handle(new BrowseMealsQuery(null, "pancake", null), CancellationToken.None);
        Assert.Single(search.Data!.Items);

        var lowCalories = await handler.Handle(new BrowseMealsQuery(null, null, 360), CancellationToken.None);
        Assert.Single(lowCalories.Data!.Items);
        Assert.All(all.Data.Items, item => Assert.Equal("kcal", item.CaloriesUnit));
    }

    [Fact]
    public async Task GetById_ActiveMeal_ReturnsDetailsWithUnits()
    {
        var meal = Seed("Oatmeal", MealType.Breakfast, 350, 10m);

        var response = await new GetMealByIdQueryHandler(_repository)
            .Handle(new GetMealByIdQuery(meal.Id), CancellationToken.None);

        Assert.True(response.Success);
        Assert.Equal("g", response.Data!.ProteinUnit);
    }

    // ---------- Input validation ----------

    [Theory]
    [InlineData("", 100, 5, false)]
    [InlineData("Valid", -1, 5, false)]
    [InlineData("Valid", 100, -0.5, false)]
    [InlineData("Valid", 100, 5, true)]
    public void CreateValidator_ChecksNameAndNonNegativeValues(string name, int calories, double protein, bool expectedValid)
    {
        var validator = new CreateMealCommandValidator();

        var result = validator.Validate(new CreateMealCommand(name, MealType.Lunch, calories, (decimal)protein));

        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public void CreateValidator_InvalidMealTypeOrTooLongName_Fails()
    {
        var validator = new CreateMealCommandValidator();

        Assert.False(validator.Validate(new CreateMealCommand("Ok", (MealType)99, 100, 5m)).IsValid);
        Assert.False(validator.Validate(new CreateMealCommand(new string('x', 151), MealType.Lunch, 100, 5m)).IsValid);
    }

    [Fact]
    public void UpdateValidator_EmptyId_Fails()
    {
        var validator = new UpdateMealCommandValidator();

        Assert.False(validator.Validate(new UpdateMealCommand(Guid.Empty, "Ok", MealType.Lunch, 100, 5m)).IsValid);
    }

    [Fact]
    public void BrowseValidator_NegativeMaxCaloriesOrInvalidType_Fails()
    {
        var validator = new BrowseMealsQueryValidator();

        Assert.False(validator.Validate(new BrowseMealsQuery(null, null, -5)).IsValid);
        Assert.False(validator.Validate(new BrowseMealsQuery((MealType)99, null, null)).IsValid);
        Assert.True(validator.Validate(new BrowseMealsQuery(MealType.Lunch, "rice", 500)).IsValid);
    }

    [Fact]
    public void IdValidators_EmptyGuid_Fail()
    {
        Assert.False(new GetMealByIdQueryValidator().Validate(new GetMealByIdQuery(Guid.Empty)).IsValid);
        Assert.False(new DeactivateMealCommandValidator().Validate(new DeactivateMealCommand(Guid.Empty)).IsValid);
        Assert.False(new ActivateMealCommandValidator().Validate(new ActivateMealCommand(Guid.Empty)).IsValid);
    }
}
