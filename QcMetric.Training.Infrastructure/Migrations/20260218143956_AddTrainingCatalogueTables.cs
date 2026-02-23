using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainingCatalogueTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tr_TrainingCatalogues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrainingSpecification = table.Column<int>(type: "int", nullable: false),
                    ExternalClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExternalClientName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Instructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Version = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CategoryName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SubCategories = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TrainingType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DeliveryMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DurationValue = table.Column<int>(type: "int", nullable: true),
                    DurationUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    MinimumTimeValue = table.Column<int>(type: "int", nullable: true),
                    MinimumTimeUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DueDays = table.Column<int>(type: "int", nullable: true),
                    RetrainingDays = table.Column<int>(type: "int", nullable: true),
                    MeetingPlatformId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MeetingPlatformName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MeetingLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaxPeople = table.Column<int>(type: "int", nullable: true),
                    DepartmentIds = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    DepartmentNames = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    LocationIds = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    LocationNames = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    AssessmentRequired = table.Column<bool>(type: "bit", nullable: false),
                    ExamId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExamName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CertificationValidity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VerificationRequired = table.Column<bool>(type: "bit", nullable: false),
                    AllowVoluntaryEnrollment = table.Column<bool>(type: "bit", nullable: false),
                    SupervisorApprovalRequired = table.Column<bool>(type: "bit", nullable: false),
                    FileUploadRequired = table.Column<bool>(type: "bit", nullable: false),
                    ShowMaterialChanges = table.Column<bool>(type: "bit", nullable: false),
                    TrainingReviewerId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrainingReviewerName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    EnrolledCount = table.Column<int>(type: "int", nullable: false),
                    CompletedCount = table.Column<int>(type: "int", nullable: false),
                    PrerequisitesRequiredCount = table.Column<int>(type: "int", nullable: false),
                    PrerequisitesOptionalCount = table.Column<int>(type: "int", nullable: false),
                    MaterialsCount = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_tr_TrainingCatalogues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tr_TrainingCatalogueMaterials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingCatalogueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaterialCategory = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StorageUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MandatoryOption = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_tr_TrainingCatalogueMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_TrainingCatalogueMaterials_tr_TrainingCatalogues_TrainingCatalogueId",
                        column: x => x.TrainingCatalogueId,
                        principalTable: "tr_TrainingCatalogues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_TrainingCataloguePrerequisites",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingCatalogueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrerequisiteTrainingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrerequisiteTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PrerequisiteCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_tr_TrainingCataloguePrerequisites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_TrainingCataloguePrerequisites_tr_TrainingCatalogues_TrainingCatalogueId",
                        column: x => x.TrainingCatalogueId,
                        principalTable: "tr_TrainingCatalogues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogueMaterials_TrainingCatalogueId",
                table: "tr_TrainingCatalogueMaterials",
                column: "TrainingCatalogueId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCataloguePrerequisites_TrainingCatalogueId",
                table: "tr_TrainingCataloguePrerequisites",
                column: "TrainingCatalogueId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCataloguePrerequisites_TrainingCatalogueId_PrerequisiteTrainingId",
                table: "tr_TrainingCataloguePrerequisites",
                columns: new[] { "TrainingCatalogueId", "PrerequisiteTrainingId" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogues_CategoryId",
                table: "tr_TrainingCatalogues",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogues_Code",
                table: "tr_TrainingCatalogues",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogues_ExamId",
                table: "tr_TrainingCatalogues",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogues_ExternalClientId",
                table: "tr_TrainingCatalogues",
                column: "ExternalClientId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogues_MeetingPlatformId",
                table: "tr_TrainingCatalogues",
                column: "MeetingPlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogues_Status",
                table: "tr_TrainingCatalogues",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogues_TenantId",
                table: "tr_TrainingCatalogues",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingCatalogues_TenantId_Code",
                table: "tr_TrainingCatalogues",
                columns: new[] { "TenantId", "Code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tr_TrainingCatalogueMaterials");

            migrationBuilder.DropTable(
                name: "tr_TrainingCataloguePrerequisites");

            migrationBuilder.DropTable(
                name: "tr_TrainingCatalogues");
        }
    }
}
