using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Era_1291250.Migrations
{
    /// <inheritdoc />
    public partial class AddInstructorToTraineeCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstructorId",
                table: "TraineeCourses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TraineeCourses_InstructorId",
                table: "TraineeCourses",
                column: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_TraineeCourses_Instructors_InstructorId",
                table: "TraineeCourses",
                column: "InstructorId",
                principalTable: "Instructors",
                principalColumn: "InstructorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TraineeCourses_Instructors_InstructorId",
                table: "TraineeCourses");

            migrationBuilder.DropIndex(
                name: "IX_TraineeCourses_InstructorId",
                table: "TraineeCourses");

            migrationBuilder.DropColumn(
                name: "InstructorId",
                table: "TraineeCourses");
        }
    }
}
