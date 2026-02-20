using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddArchiveSignatureFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArchiveRemarks",
                table: "tr_TrainingCatalogues",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArchiveSignatureUrl",
                table: "tr_TrainingCatalogues",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAt",
                table: "tr_TrainingCatalogues",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArchivedBy",
                table: "tr_TrainingCatalogues",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArchiveRemarks",
                table: "tr_TrainingCatalogues");

            migrationBuilder.DropColumn(
                name: "ArchiveSignatureUrl",
                table: "tr_TrainingCatalogues");

            migrationBuilder.DropColumn(
                name: "ArchivedAt",
                table: "tr_TrainingCatalogues");

            migrationBuilder.DropColumn(
                name: "ArchivedBy",
                table: "tr_TrainingCatalogues");
        }
    }
}
