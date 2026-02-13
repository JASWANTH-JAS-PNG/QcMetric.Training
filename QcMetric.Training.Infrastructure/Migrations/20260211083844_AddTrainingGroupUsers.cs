using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainingGroupUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tr_TrainingGroupUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LocationId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LocationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DepartmentId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DepartmentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RoleName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("PK_tr_TrainingGroupUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_TrainingGroupUsers_tr_TrainingGroups_TrainingGroupId",
                        column: x => x.TrainingGroupId,
                        principalTable: "tr_TrainingGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_DepartmentId",
                table: "tr_TrainingGroupUsers",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_LocationId",
                table: "tr_TrainingGroupUsers",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_RoleId",
                table: "tr_TrainingGroupUsers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_TrainingGroupId",
                table: "tr_TrainingGroupUsers",
                column: "TrainingGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_TrainingGroupId_UserId",
                table: "tr_TrainingGroupUsers",
                columns: new[] { "TrainingGroupId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingGroupUsers_UserId",
                table: "tr_TrainingGroupUsers",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tr_TrainingGroupUsers");
        }
    }
}
