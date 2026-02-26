using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPolymorphicEntityFieldsToTrainingGroupUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingGroupUsers_TrainingGroupId_UserId",
                table: "tr_TrainingGroupUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "TrainingGroupId",
                table: "tr_TrainingGroupUsers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "EntityCode",
                table: "tr_TrainingGroupUsers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "TrainingGroup");

            migrationBuilder.AddColumn<Guid>(
                name: "EntityId",
                table: "tr_TrainingGroupUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "EntityType",
                table: "tr_TrainingGroupUsers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Member");

            // Backfill EntityId from TrainingGroupId for existing rows
            migrationBuilder.Sql(
                "UPDATE tr_TrainingGroupUsers SET EntityId = TrainingGroupId WHERE TrainingGroupId IS NOT NULL AND EntityId = '00000000-0000-0000-0000-000000000000'");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_EntityCode",
                table: "tr_TrainingGroupUsers",
                column: "EntityCode");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_EntityId",
                table: "tr_TrainingGroupUsers",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_EntityId_UserId_EntityType",
                table: "tr_TrainingGroupUsers",
                columns: new[] { "EntityId", "UserId", "EntityType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_EntityType",
                table: "tr_TrainingGroupUsers",
                column: "EntityType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingGroupUsers_EntityCode",
                table: "tr_TrainingGroupUsers");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingGroupUsers_EntityId",
                table: "tr_TrainingGroupUsers");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingGroupUsers_EntityId_UserId_EntityType",
                table: "tr_TrainingGroupUsers");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingGroupUsers_EntityType",
                table: "tr_TrainingGroupUsers");

            migrationBuilder.DropColumn(
                name: "EntityCode",
                table: "tr_TrainingGroupUsers");

            migrationBuilder.DropColumn(
                name: "EntityId",
                table: "tr_TrainingGroupUsers");

            migrationBuilder.DropColumn(
                name: "EntityType",
                table: "tr_TrainingGroupUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "TrainingGroupId",
                table: "tr_TrainingGroupUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_TrainingGroupId_UserId",
                table: "tr_TrainingGroupUsers",
                columns: new[] { "TrainingGroupId", "UserId" },
                unique: true);
        }
    }
}
