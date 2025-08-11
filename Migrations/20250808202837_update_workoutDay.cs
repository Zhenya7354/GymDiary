using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymDiary.Migrations
{
    /// <inheritdoc />
    public partial class update_workoutDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_workouts_workoutSets_workoutSetIdId",
                table: "workouts");

            migrationBuilder.DropIndex(
                name: "IX_workouts_workoutSetIdId",
                table: "workouts");

            migrationBuilder.DropColumn(
                name: "workoutSetIdId",
                table: "workouts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "workoutSetIdId",
                table: "workouts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_workouts_workoutSetIdId",
                table: "workouts",
                column: "workoutSetIdId");

            migrationBuilder.AddForeignKey(
                name: "FK_workouts_workoutSets_workoutSetIdId",
                table: "workouts",
                column: "workoutSetIdId",
                principalTable: "workoutSets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
