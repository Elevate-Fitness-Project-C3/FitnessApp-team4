using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NutritionService.Migrations
{
    /// <inheritdoc />
    public partial class SeedMeals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Meals",
                columns: new[] { "Id", "Calories", "CreatedAtUtc", "IsActive", "MealType", "Name", "ProteinGrams", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { new Guid("a1000000-0000-0000-0000-000000000001"), 350, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Breakfast", "Oatmeal with Banana", 10m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000002"), 400, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Breakfast", "Scrambled Eggs with Toast", 24m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000003"), 250, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Breakfast", "Greek Yogurt with Berries", 18m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000004"), 420, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Breakfast", "Protein Pancakes", 30m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000005"), 550, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Lunch", "Grilled Chicken Rice Bowl", 45m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000006"), 450, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Lunch", "Tuna Salad Sandwich", 32m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000007"), 400, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Lunch", "Lentil Soup with Bread", 20m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000008"), 600, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Lunch", "Beef Kofta with Vegetables", 40m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000009"), 520, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Dinner", "Baked Salmon with Vegetables", 38m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000010"), 480, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Dinner", "Chicken Stir Fry", 40m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000011"), 380, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Dinner", "Vegetable Omelette", 26m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000012"), 580, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Dinner", "Turkey Meatballs with Pasta", 42m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000013"), 200, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Snack", "Apple with Peanut Butter", 6m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000014"), 160, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Snack", "Boiled Eggs (2)", 12m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000015"), 180, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Snack", "Cottage Cheese Cup", 20m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("a1000000-0000-0000-0000-000000000016"), 220, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), true, "Snack", "Mixed Nuts", 7m, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Meals",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000016"));
        }
    }
}
