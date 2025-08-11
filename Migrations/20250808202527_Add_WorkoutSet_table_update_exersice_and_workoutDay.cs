using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymDiary.Migrations
{
    /// <inheritdoc />
    public partial class Add_WorkoutSet_table_update_exersice_and_workoutDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExerciseId",
                table: "workouts");

            migrationBuilder.DropColumn(
                name: "Reps",
                table: "workouts");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "workouts");

            migrationBuilder.RenameColumn(
                name: "Sets",
                table: "workouts",
                newName: "workoutSetIdId");

            migrationBuilder.AddColumn<int>(
                name: "WorkoutDayId",
                table: "exercises",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "workoutSets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExerciseId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    Reps = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_workoutSets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_workoutSets_exercises_ExerciseId",
                        column: x => x.ExerciseId,
                        principalTable: "exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_workouts_workoutSetIdId",
                table: "workouts",
                column: "workoutSetIdId");

            migrationBuilder.CreateIndex(
                name: "IX_exercises_WorkoutDayId",
                table: "exercises",
                column: "WorkoutDayId");

            migrationBuilder.CreateIndex(
                name: "IX_workoutSets_ExerciseId",
                table: "workoutSets",
                column: "ExerciseId");

            migrationBuilder.AddForeignKey(
                name: "FK_exercises_workouts_WorkoutDayId",
                table: "exercises",
                column: "WorkoutDayId",
                principalTable: "workouts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_workouts_workoutSets_workoutSetIdId",
                table: "workouts",
                column: "workoutSetIdId",
                principalTable: "workoutSets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_exercises_workouts_WorkoutDayId",
                table: "exercises");

            migrationBuilder.DropForeignKey(
                name: "FK_workouts_workoutSets_workoutSetIdId",
                table: "workouts");

            migrationBuilder.DropTable(
                name: "workoutSets");

            migrationBuilder.DropIndex(
                name: "IX_workouts_workoutSetIdId",
                table: "workouts");

            migrationBuilder.DropIndex(
                name: "IX_exercises_WorkoutDayId",
                table: "exercises");

            migrationBuilder.DropColumn(
                name: "WorkoutDayId",
                table: "exercises");

            migrationBuilder.RenameColumn(
                name: "workoutSetIdId",
                table: "workouts",
                newName: "Sets");

            migrationBuilder.AddColumn<int>(
                name: "ExerciseId",
                table: "workouts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Reps",
                table: "workouts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Weight",
                table: "workouts",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
