using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QcMetric.Training.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClassroomTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tr_Classrooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainingCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeliveryMode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainerIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainerNames = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusChangedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusChangedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalCapacity = table.Column<int>(type: "int", nullable: false),
                    TotalAttendees = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_tr_Classrooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tr_ClassroomSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SessionNumber = table.Column<int>(type: "int", nullable: false),
                    PlatformType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MeetingPlatformId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VirtualLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RoomName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoomCapacity = table.Column<int>(type: "int", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    DurationUnit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssignedTrainerId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssignedTrainerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreviousTrainerId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreviousTrainerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrainerChangedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrainerChangedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrainerChangeReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaxParticipants = table.Column<int>(type: "int", nullable: false),
                    CurrentParticipants = table.Column<int>(type: "int", nullable: false),
                    AttendanceFinalized = table.Column<bool>(type: "bit", nullable: false),
                    AttendanceFinalizedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AttendanceFinalizedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_tr_ClassroomSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_ClassroomSessions_tr_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalTable: "tr_Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tr_ClassroomSessions_tr_MeetingPlatforms_MeetingPlatformId",
                        column: x => x.MeetingPlatformId,
                        principalTable: "tr_MeetingPlatforms",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tr_ClassroomSessions_tr_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "tr_Rooms",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tr_ClassroomTrainers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainerId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainerEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssignedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RemovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RemovedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RemovalReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SessionsConducted = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_tr_ClassroomTrainers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_ClassroomTrainers_tr_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalTable: "tr_Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_ClassroomSessionParticipants",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttendanceStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssignedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreviousSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReassignmentReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReassignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReassignedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotificationSent = table.Column<bool>(type: "bit", nullable: false),
                    NotificationSentAt = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_tr_ClassroomSessionParticipants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_ClassroomSessionParticipants_tr_ClassroomSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "tr_ClassroomSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_SessionTrainerHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainerId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainerEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssignedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnassignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UnassignedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnassignReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SessionsConducted = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_tr_SessionTrainerHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_SessionTrainerHistory_tr_ClassroomSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "tr_ClassroomSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_ClassroomAttendances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParticipantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttendanceStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttendanceMarkedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttendanceMarkedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_tr_ClassroomAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tr_ClassroomAttendances_tr_ClassroomSessionParticipants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "tr_ClassroomSessionParticipants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_tr_ClassroomAttendances_tr_ClassroomSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "tr_ClassroomSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tr_ClassroomAttendances_ParticipantId",
                table: "tr_ClassroomAttendances",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_ClassroomAttendances_SessionId",
                table: "tr_ClassroomAttendances",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_ClassroomSessionParticipants_SessionId",
                table: "tr_ClassroomSessionParticipants",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_ClassroomSessions_ClassroomId",
                table: "tr_ClassroomSessions",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_ClassroomSessions_MeetingPlatformId",
                table: "tr_ClassroomSessions",
                column: "MeetingPlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_ClassroomSessions_RoomId",
                table: "tr_ClassroomSessions",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_ClassroomTrainers_ClassroomId",
                table: "tr_ClassroomTrainers",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_tr_SessionTrainerHistory_SessionId",
                table: "tr_SessionTrainerHistory",
                column: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tr_ClassroomAttendances");

            migrationBuilder.DropTable(
                name: "tr_ClassroomTrainers");

            migrationBuilder.DropTable(
                name: "tr_SessionTrainerHistory");

            migrationBuilder.DropTable(
                name: "tr_ClassroomSessionParticipants");

            migrationBuilder.DropTable(
                name: "tr_ClassroomSessions");

            migrationBuilder.DropTable(
                name: "tr_Classrooms");
        }
    }
}
