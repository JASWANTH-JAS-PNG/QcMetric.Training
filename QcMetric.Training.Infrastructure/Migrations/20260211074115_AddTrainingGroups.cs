using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainingGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tr_TrainingGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GroupCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GroupType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfMembers = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainingsAssigned = table.Column<int>(type: "int", nullable: false),
                    AutoCreated = table.Column<bool>(type: "bit", nullable: false),
                    LinkedEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkedEntityId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SelectedLocationIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberUserIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CompletedCount = table.Column<int>(type: "int", nullable: false),
                    InProgressCount = table.Column<int>(type: "int", nullable: false),
                    PendingCount = table.Column<int>(type: "int", nullable: false),
                    TenantId = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_tr_TrainingGroups", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tr_TrainingGroups");
        }
    }
}
