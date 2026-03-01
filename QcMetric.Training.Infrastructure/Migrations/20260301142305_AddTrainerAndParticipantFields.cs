using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainerAndParticipantFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "tr_ClassroomTrainers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "tr_ClassroomTrainers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "tr_ClassroomSessionParticipants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "tr_ClassroomSessionParticipants",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Department",
                table: "tr_ClassroomTrainers");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "tr_ClassroomTrainers");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "tr_ClassroomSessionParticipants");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "tr_ClassroomSessionParticipants");
        }
    }
}
