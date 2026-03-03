using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainingAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tr_TrainingAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignmentCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrainingType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrainingEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TrainingCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DeliveryMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AssigneeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TrainingGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TrainingGroupName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ExamRequired = table.Column<bool>(type: "bit", nullable: false),
                    ExamId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExamName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Progress = table.Column<int>(type: "int", nullable: false),
                    ExamScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    ExamPassed = table.Column<bool>(type: "bit", nullable: true),
                    AssignedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ActionComments = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ActionSignature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    TenantId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PlantLocationId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tr_TrainingAssignments", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_AssignmentCode",
                table: "tr_TrainingAssignments",
                column: "AssignmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_Status",
                table: "tr_TrainingAssignments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_TenantId",
                table: "tr_TrainingAssignments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_TenantId_TrainingEntityId_UserId",
                table: "tr_TrainingAssignments",
                columns: new[] { "TenantId", "TrainingEntityId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_TrainingEntityId",
                table: "tr_TrainingAssignments",
                column: "TrainingEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_TrainingGroupId",
                table: "tr_TrainingAssignments",
                column: "TrainingGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_UserId",
                table: "tr_TrainingAssignments",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tr_TrainingAssignments");
        }
    }
}
