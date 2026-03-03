using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceTrainingFKsWithTypeId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_CurriculumId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_TrainingCourseId",
                table: "tr_TrainingAssignments");

            // Rename TrainingCourseId → TypeId (preserves Training/Course data)
            migrationBuilder.RenameColumn(
                name: "TrainingCourseId",
                table: "tr_TrainingAssignments",
                newName: "TypeId");

            // Copy CurriculumId into TypeId for Curriculum-type assignments
            migrationBuilder.Sql(
                "UPDATE tr_TrainingAssignments SET TypeId = CurriculumId WHERE TrainingType = 'Curriculum' AND CurriculumId IS NOT NULL");

            migrationBuilder.DropColumn(
                name: "CurriculumId",
                table: "tr_TrainingAssignments");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_TypeId",
                table: "tr_TrainingAssignments",
                column: "TypeId",
                filter: "[TypeId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_TypeId",
                table: "tr_TrainingAssignments");

            migrationBuilder.RenameColumn(
                name: "TypeId",
                table: "tr_TrainingAssignments",
                newName: "TrainingCourseId");

            migrationBuilder.AddColumn<Guid>(
                name: "CurriculumId",
                table: "tr_TrainingAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_CurriculumId",
                table: "tr_TrainingAssignments",
                column: "CurriculumId",
                filter: "[CurriculumId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_TrainingCourseId",
                table: "tr_TrainingAssignments",
                column: "TrainingCourseId",
                filter: "[TrainingCourseId] IS NOT NULL");
        }
    }
}
