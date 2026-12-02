using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NameActiveWorkoutSessionIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_WorkoutSessions_UserTrainingProgramId",
                table: "WorkoutSessions",
                newName: "UX_WorkoutSessions_Active_UserTrainingProgram");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "UX_WorkoutSessions_Active_UserTrainingProgram",
                table: "WorkoutSessions",
                newName: "IX_WorkoutSessions_UserTrainingProgramId");
        }
    }
}
