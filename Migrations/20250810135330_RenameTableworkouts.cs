using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymDiary.Migrations
{
    /// <inheritdoc />
    public partial class RenameTableworkouts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_exercises_workouts_WorkoutDayId",
                table: "exercises");

            migrationBuilder.DropTable(
                name: "workouts");

            migrationBuilder.CreateTable(
                name: "workoutDays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_workoutDays", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_exercises_workoutDays_WorkoutDayId",
                table: "exercises",
                column: "WorkoutDayId",
                principalTable: "workoutDays",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_exercises_workoutDays_WorkoutDayId",
                table: "exercises");

            migrationBuilder.DropTable(
                name: "workoutDays");

            migrationBuilder.CreateTable(
                name: "workouts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_workouts", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_exercises_workouts_WorkoutDayId",
                table: "exercises",
                column: "WorkoutDayId",
                principalTable: "workouts",
                principalColumn: "Id");
        }
    }
}
