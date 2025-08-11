using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymDiary.Migrations
{
    /// <inheritdoc />
    public partial class UpdateClassesFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MuscleName",
                table: "muscleGroups",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "MuscleGroupId",
                table: "muscleGroups",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "muscleGroups",
                newName: "MuscleName");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "muscleGroups",
                newName: "MuscleGroupId");
        }
    }
}
