using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedUsersAndTrainersToTrainingCatalogue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedUserIds",
                table: "tr_TrainingCatalogues",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedUserNames",
                table: "tr_TrainingCatalogues",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainerIds",
                table: "tr_TrainingCatalogues",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainerNames",
                table: "tr_TrainingCatalogues",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedUserIds",
                table: "tr_TrainingCatalogues");

            migrationBuilder.DropColumn(
                name: "AssignedUserNames",
                table: "tr_TrainingCatalogues");

            migrationBuilder.DropColumn(
                name: "TrainerIds",
                table: "tr_TrainingCatalogues");

            migrationBuilder.DropColumn(
                name: "TrainerNames",
                table: "tr_TrainingCatalogues");
        }
    }
}
