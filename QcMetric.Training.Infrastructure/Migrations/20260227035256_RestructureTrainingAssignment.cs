using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RestructureTrainingAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_AssignmentCode",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_Status",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_TenantId_TrainingEntityId_UserId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_TrainingEntityId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_TrainingGroupId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_UserId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "ActionComments",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "ActionSignature",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignedBy",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssigneeType",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignmentCode",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "DeliveryMethod",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "ExamName",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "ExamPassed",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "ExamRequired",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "ExamScore",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "TrainingCode",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "TrainingEntityId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "TrainingGroupName",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "TrainingTitle",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "tr_TrainingAssignments");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "tr_TrainingAssignments",
                newName: "AssignedByUserId");

            migrationBuilder.RenameColumn(
                name: "TrainingGroupId",
                table: "tr_TrainingAssignments",
                newName: "TrainingCourseId");

            migrationBuilder.RenameColumn(
                name: "StartedDate",
                table: "tr_TrainingAssignments",
                newName: "ValidityFromDate");

            migrationBuilder.RenameColumn(
                name: "Progress",
                table: "tr_TrainingAssignments",
                newName: "VersionNumber");

            migrationBuilder.RenameColumn(
                name: "IsMandatory",
                table: "tr_TrainingAssignments",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "ExamId",
                table: "tr_TrainingAssignments",
                newName: "CurriculumId");

            migrationBuilder.AlterColumn<string>(
                name: "TrainingType",
                table: "tr_TrainingAssignments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                table: "tr_TrainingAssignments",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "AssignedToDepartmentId",
                table: "tr_TrainingAssignments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedToGroupId",
                table: "tr_TrainingAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedToOrganizationId",
                table: "tr_TrainingAssignments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedToPlantId",
                table: "tr_TrainingAssignments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedToRoleId",
                table: "tr_TrainingAssignments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedToUserId",
                table: "tr_TrainingAssignments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignmentLevel",
                table: "tr_TrainingAssignments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "tr_TrainingAssignments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ValidityDays",
                table: "tr_TrainingAssignments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tr_TrainingAssignmentVersions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    ChangeType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SnapshotData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedByUserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangeReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_tr_TrainingAssignmentVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_TrainingAssignmentVersions_tr_TrainingAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "tr_TrainingAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_UserCurriculumProgressEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurriculumId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalCourses = table.Column<int>(type: "int", nullable: false),
                    CompletedCourses = table.Column<int>(type: "int", nullable: false),
                    InProgressCourses = table.Column<int>(type: "int", nullable: false),
                    OverallPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_tr_UserCurriculumProgressEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_UserCurriculumProgressEntries_tr_TrainingAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "tr_TrainingAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_UserTrainingRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TrainingCourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Score = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    ResultStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Progress = table.Column<int>(type: "int", nullable: false),
                    AttemptNumber = table.Column<int>(type: "int", nullable: false),
                    IsLatestAttempt = table.Column<bool>(type: "bit", nullable: false),
                    IsRetraining = table.Column<bool>(type: "bit", nullable: false),
                    PreviousRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ActionComments = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ActionSignature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_tr_UserTrainingRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_UserTrainingRecords_tr_UserTrainingRecords_PreviousRecordId",
                        column: x => x.PreviousRecordId,
                        principalTable: "tr_UserTrainingRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tr_TrainingAssignmentChangeLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_tr_TrainingAssignmentChangeLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_TrainingAssignmentChangeLogs_tr_TrainingAssignmentVersions_VersionId",
                        column: x => x.VersionId,
                        principalTable: "tr_TrainingAssignmentVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_TrainingEvidences",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EvidenceType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: true),
                    MimeType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CertificateNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IssuedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IssuedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CertificateExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    VerifiedByUserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_tr_TrainingEvidences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_TrainingEvidences_tr_UserTrainingRecords_RecordId",
                        column: x => x.RecordId,
                        principalTable: "tr_UserTrainingRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_TrainingNotifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NotificationType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NotificationChannel = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MessageBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    ScheduledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    MaxRetries = table.Column<int>(type: "int", nullable: false),
                    NextRetryAt = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_tr_TrainingNotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_TrainingNotifications_tr_TrainingAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "tr_TrainingAssignments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tr_TrainingNotifications_tr_UserTrainingRecords_RecordId",
                        column: x => x.RecordId,
                        principalTable: "tr_UserTrainingRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tr_TrainingRetrainingSchedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginalRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginalAssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TrainingCourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurriculumId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ScheduledRetrainingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GracePeriodDays = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    NewRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NewAssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_tr_TrainingRetrainingSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_TrainingRetrainingSchedules_tr_TrainingAssignments_OriginalAssignmentId",
                        column: x => x.OriginalAssignmentId,
                        principalTable: "tr_TrainingAssignments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tr_TrainingRetrainingSchedules_tr_UserTrainingRecords_OriginalRecordId",
                        column: x => x.OriginalRecordId,
                        principalTable: "tr_UserTrainingRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tr_UserTrainingRecordAssignmentMaps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceCurriculumId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_tr_UserTrainingRecordAssignmentMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_UserTrainingRecordAssignmentMaps_tr_TrainingAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "tr_TrainingAssignments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tr_UserTrainingRecordAssignmentMaps_tr_UserTrainingRecords_RecordId",
                        column: x => x.RecordId,
                        principalTable: "tr_UserTrainingRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_AssignedToDepartmentId",
                table: "tr_TrainingAssignments",
                column: "AssignedToDepartmentId",
                filter: "[AssignedToDepartmentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_AssignedToGroupId",
                table: "tr_TrainingAssignments",
                column: "AssignedToGroupId",
                filter: "[AssignedToGroupId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_AssignedToOrganizationId",
                table: "tr_TrainingAssignments",
                column: "AssignedToOrganizationId",
                filter: "[AssignedToOrganizationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_AssignedToPlantId",
                table: "tr_TrainingAssignments",
                column: "AssignedToPlantId",
                filter: "[AssignedToPlantId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_AssignedToRoleId",
                table: "tr_TrainingAssignments",
                column: "AssignedToRoleId",
                filter: "[AssignedToRoleId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_AssignedToUserId",
                table: "tr_TrainingAssignments",
                column: "AssignedToUserId",
                filter: "[AssignedToUserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_CurriculumId",
                table: "tr_TrainingAssignments",
                column: "CurriculumId",
                filter: "[CurriculumId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_IsActive_AssignmentLevel",
                table: "tr_TrainingAssignments",
                columns: new[] { "IsActive", "AssignmentLevel" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_TrainingCourseId",
                table: "tr_TrainingAssignments",
                column: "TrainingCourseId",
                filter: "[TrainingCourseId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignmentChangeLogs_VersionId",
                table: "tr_TrainingAssignmentChangeLogs",
                column: "VersionId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignmentVersions_AssignmentId_VersionNumber",
                table: "tr_TrainingAssignmentVersions",
                columns: new[] { "AssignmentId", "VersionNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingEvidences_RecordId",
                table: "tr_TrainingEvidences",
                column: "RecordId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingNotifications_AssignmentId",
                table: "tr_TrainingNotifications",
                column: "AssignmentId",
                filter: "[AssignmentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingNotifications_RecordId",
                table: "tr_TrainingNotifications",
                column: "RecordId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingNotifications_Status_ScheduledAt",
                table: "tr_TrainingNotifications",
                columns: new[] { "Status", "ScheduledAt" },
                filter: "[Status] IN ('Pending','Queued')");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingNotifications_UserId_Status",
                table: "tr_TrainingNotifications",
                columns: new[] { "UserId", "Status" })
                .Annotation("SqlServer:Include", new[] { "NotificationType", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingRetrainingSchedules_OriginalAssignmentId",
                table: "tr_TrainingRetrainingSchedules",
                column: "OriginalAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingRetrainingSchedules_OriginalRecordId",
                table: "tr_TrainingRetrainingSchedules",
                column: "OriginalRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingRetrainingSchedules_Status_ScheduledRetrainingDate",
                table: "tr_TrainingRetrainingSchedules",
                columns: new[] { "Status", "ScheduledRetrainingDate" },
                filter: "[Status] = 'Scheduled'");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingRetrainingSchedules_UserId_TrainingCourseId",
                table: "tr_TrainingRetrainingSchedules",
                columns: new[] { "UserId", "TrainingCourseId" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserCurriculumProgressEntries_AssignmentId",
                table: "tr_UserCurriculumProgressEntries",
                column: "AssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserCurriculumProgressEntries_CurriculumId",
                table: "tr_UserCurriculumProgressEntries",
                column: "CurriculumId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserCurriculumProgressEntries_UserId_AssignmentId_CurriculumId",
                table: "tr_UserCurriculumProgressEntries",
                columns: new[] { "UserId", "AssignmentId", "CurriculumId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserCurriculumProgressEntries_UserId_Status",
                table: "tr_UserCurriculumProgressEntries",
                columns: new[] { "UserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserTrainingRecordAssignmentMaps_AssignmentId",
                table: "tr_UserTrainingRecordAssignmentMaps",
                column: "AssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserTrainingRecordAssignmentMaps_RecordId_AssignmentId_SourceCurriculumId",
                table: "tr_UserTrainingRecordAssignmentMaps",
                columns: new[] { "RecordId", "AssignmentId", "SourceCurriculumId" },
                unique: true,
                filter: "[SourceCurriculumId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserTrainingRecordAssignmentMaps_SourceCurriculumId",
                table: "tr_UserTrainingRecordAssignmentMaps",
                column: "SourceCurriculumId",
                filter: "[SourceCurriculumId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserTrainingRecords_DueDate",
                table: "tr_UserTrainingRecords",
                column: "DueDate",
                filter: "[DueDate] IS NOT NULL AND [Status] <> 'Completed' AND [Status] <> 'Cancelled' AND [Status] <> 'Waived'");

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserTrainingRecords_PreviousRecordId",
                table: "tr_UserTrainingRecords",
                column: "PreviousRecordId",
                filter: "[PreviousRecordId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserTrainingRecords_TrainingCourseId_IsActive",
                table: "tr_UserTrainingRecords",
                columns: new[] { "TrainingCourseId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserTrainingRecords_UserId_Status",
                table: "tr_UserTrainingRecords",
                columns: new[] { "UserId", "Status" })
                .Annotation("SqlServer:Include", new[] { "TrainingCourseId", "CompletedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_tr_UserTrainingRecords_ValidUntil",
                table: "tr_UserTrainingRecords",
                column: "ValidUntil",
                filter: "[ValidUntil] IS NOT NULL AND [IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tr_TrainingAssignmentChangeLogs");

            migrationBuilder.DropTable(
                name: "tr_TrainingEvidences");

            migrationBuilder.DropTable(
                name: "tr_TrainingNotifications");

            migrationBuilder.DropTable(
                name: "tr_TrainingRetrainingSchedules");

            migrationBuilder.DropTable(
                name: "tr_UserCurriculumProgressEntries");

            migrationBuilder.DropTable(
                name: "tr_UserTrainingRecordAssignmentMaps");

            migrationBuilder.DropTable(
                name: "tr_TrainingAssignmentVersions");

            migrationBuilder.DropTable(
                name: "tr_UserTrainingRecords");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_AssignedToDepartmentId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_AssignedToGroupId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_AssignedToOrganizationId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_AssignedToPlantId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_AssignedToRoleId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_AssignedToUserId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_CurriculumId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_IsActive_AssignmentLevel",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_tr_TrainingAssignments_TrainingCourseId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignedToDepartmentId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignedToGroupId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignedToOrganizationId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignedToPlantId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignedToRoleId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "AssignmentLevel",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "tr_TrainingAssignments");

            migrationBuilder.DropColumn(
                name: "ValidityDays",
                table: "tr_TrainingAssignments");

            migrationBuilder.RenameColumn(
                name: "VersionNumber",
                table: "tr_TrainingAssignments",
                newName: "Progress");

            migrationBuilder.RenameColumn(
                name: "ValidityFromDate",
                table: "tr_TrainingAssignments",
                newName: "StartedDate");

            migrationBuilder.RenameColumn(
                name: "TrainingCourseId",
                table: "tr_TrainingAssignments",
                newName: "TrainingGroupId");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "tr_TrainingAssignments",
                newName: "IsMandatory");

            migrationBuilder.RenameColumn(
                name: "CurriculumId",
                table: "tr_TrainingAssignments",
                newName: "ExamId");

            migrationBuilder.RenameColumn(
                name: "AssignedByUserId",
                table: "tr_TrainingAssignments",
                newName: "UserId");

            migrationBuilder.AlterColumn<string>(
                name: "TrainingType",
                table: "tr_TrainingAssignments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                table: "tr_TrainingAssignments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<string>(
                name: "ActionComments",
                table: "tr_TrainingAssignments",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActionSignature",
                table: "tr_TrainingAssignments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedBy",
                table: "tr_TrainingAssignments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssigneeType",
                table: "tr_TrainingAssignments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AssignmentCode",
                table: "tr_TrainingAssignments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "tr_TrainingAssignments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryMethod",
                table: "tr_TrainingAssignments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "tr_TrainingAssignments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "tr_TrainingAssignments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExamName",
                table: "tr_TrainingAssignments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ExamPassed",
                table: "tr_TrainingAssignments",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ExamRequired",
                table: "tr_TrainingAssignments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "ExamScore",
                table: "tr_TrainingAssignments",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "tr_TrainingAssignments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "tr_TrainingAssignments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TrainingCode",
                table: "tr_TrainingAssignments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "TrainingEntityId",
                table: "tr_TrainingAssignments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "TrainingGroupName",
                table: "tr_TrainingAssignments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingTitle",
                table: "tr_TrainingAssignments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "tr_TrainingAssignments",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_AssignmentCode",
                table: "tr_TrainingAssignments",
                column: "AssignmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_tr_TrainingAssignments_Status",
                table: "tr_TrainingAssignments",
                column: "Status");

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
    }
}
