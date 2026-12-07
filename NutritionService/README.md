# NutritionService

Microservice owning nutrition goals (`NT-01`), estimated daily calorie targets (`NT-02`), meal catalog management & browsing (`NT-03`), and deterministic meal recommendations (`NT-04`).

## Database Migrations & Seeding
- **Development (Docker Compose / Local):** On startup in `Development`, `ApplyDevelopmentMigrationsAsync()` automatically applies all pending EF Core migrations (including `SeedMeals`, which seeds 16 starter meals across `Breakfast`, `Lunch`, `Dinner`, and `Snack`).
- **Staging / Production (Manual Deployment):** Automatic startup migration is disabled outside `Development`. Apply migrations explicitly before starting the service:
  ```powershell
  dotnet ef database update `
    --project NutritionService/NutritionService.csproj `
    --startup-project NutritionService/NutritionService.csproj
  ```

## Fitness Profile Service (`FP-06`) Integration Contract
`NutritionService` requests the user's current TDEE via synchronous HTTP using the caller's forwarded `Authorization: Bearer <jwt>` header:
- **Configured Endpoint:** `GET {FitnessProfile:BaseUrl}{FitnessProfile:TdeeEndpointPath}` (default: `http://fitness-profile-service:8080/api/fitness-profile/assessment/tdee`)
- **Expected Payload:**
  ```json
  {
    "isAvailable": true,
    "isOutdated": false,
    "tdee": 2400.0,
    "calculatedAtUtc": "2026-12-06T12:00:00Z",
    "unavailableReason": null
  }
  ```
- **Freshness Guarantee:** By default `FitnessProfile:RequireFreshnessTimestamp` is `true` and `FitnessProfile:MaxTdeeAgeDays` is `30`. Omitting `calculatedAtUtc` is treated as `Outdated` unless the provider contract explicitly guarantees fresh on-demand calculation (in which case set `RequireFreshnessTimestamp: false`).

## Running Automated Tests
```powershell
dotnet test NutritionService.Tests/NutritionService.Tests.csproj
```
