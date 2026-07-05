using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Era_1291250.Migrations
{
    /// <inheritdoc />
    public partial class ProfileEditApprovals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstructorEditRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InstructorId = table.Column<int>(type: "int", nullable: false),
                    RequestedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    IsRejected = table.Column<bool>(type: "bit", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstructorEditRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstructorEditRequests_Instructors_InstructorId",
                        column: x => x.InstructorId,
                        principalTable: "Instructors",
                        principalColumn: "InstructorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TraineeEditRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TraineeId = table.Column<int>(type: "int", nullable: false),
                    RequestedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedDateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestedPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    IsRejected = table.Column<bool>(type: "bit", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraineeEditRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TraineeEditRequests_Trainees_TraineeId",
                        column: x => x.TraineeId,
                        principalTable: "Trainees",
                        principalColumn: "TraineeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstructorEditRequests_InstructorId",
                table: "InstructorEditRequests",
                column: "InstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_TraineeEditRequests_TraineeId",
                table: "TraineeEditRequests",
                column: "TraineeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstructorEditRequests");

            migrationBuilder.DropTable(
                name: "TraineeEditRequests");
        }
    }
}
