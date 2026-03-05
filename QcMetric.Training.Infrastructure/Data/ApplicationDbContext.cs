using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Common;
using QcMetric.Platform.Security.Context;
using System.Linq.Expressions;
using BusinessShared.Interfaces;

namespace QcMetric.Training.Infrastructure.Data;

/// <summary>
/// Application DbContext for QcMetric.Training
/// Includes dynamic global query filters for multi-tenancy, plant location, and soft delete
/// </summary>
public class ApplicationDbContext : DbContext
{
    private readonly ITenantContextAccessor _tenantAccessor;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantContextAccessor tenantAccessor) : base(options)
    {
        _tenantAccessor = tenantAccessor;
    }

    // DbSets
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ExternalClientMaster> ExternalClientMasters => Set<ExternalClientMaster>();
    public DbSet<MeetingPlatform> MeetingPlatforms => Set<MeetingPlatform>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<TrainingGroup> TrainingGroups => Set<TrainingGroup>();
    public DbSet<TrainingGroupUser> TrainingGroupUsers => Set<TrainingGroupUser>();
    public DbSet<TrainingGroupCondition> TrainingGroupConditions => Set<TrainingGroupCondition>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();
    public DbSet<ExamQuestionOption> ExamQuestionOptions => Set<ExamQuestionOption>();
    public DbSet<ExamQuestionMatchingItem> ExamQuestionMatchingItems => Set<ExamQuestionMatchingItem>();
    public DbSet<ExamQuestionOrderItem> ExamQuestionOrderItems => Set<ExamQuestionOrderItem>();
    public DbSet<ExamCategory> ExamCategories => Set<ExamCategory>();
    public DbSet<TrainingCatalogue> TrainingCatalogues => Set<TrainingCatalogue>();
    public DbSet<TrainingCataloguePrerequisite> TrainingCataloguePrerequisites => Set<TrainingCataloguePrerequisite>();
    public DbSet<TrainingCatalogueMaterial> TrainingCatalogueMaterials => Set<TrainingCatalogueMaterial>();

    public DbSet<Curriculum> Curriculums => Set<Curriculum>();
    public DbSet<CurriculumTraining> CurriculumTrainings => Set<CurriculumTraining>();

    // Classroom DbSets
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<ClassroomSession> ClassroomSessions => Set<ClassroomSession>();
    public DbSet<ClassroomTrainer> ClassroomTrainers => Set<ClassroomTrainer>();
    public DbSet<ClassroomSessionParticipant> ClassroomSessionParticipants => Set<ClassroomSessionParticipant>();
    public DbSet<ClassroomAttendance> ClassroomAttendances => Set<ClassroomAttendance>();
  
    public DbSet<TrainingAssignment> TrainingAssignments => Set<TrainingAssignment>();
    public DbSet<TrainingAssignmentVersion> TrainingAssignmentVersions => Set<TrainingAssignmentVersion>();
    public DbSet<TrainingAssignmentChangeLog> TrainingAssignmentChangeLogs => Set<TrainingAssignmentChangeLog>();
    public DbSet<UserTrainingRecord> UserTrainingRecords => Set<UserTrainingRecord>();
    public DbSet<UserTrainingRecordAssignmentMap> UserTrainingRecordAssignmentMaps => Set<UserTrainingRecordAssignmentMap>();
    public DbSet<UserCurriculumProgress> UserCurriculumProgressEntries => Set<UserCurriculumProgress>();
    public DbSet<TrainingEvidence> TrainingEvidences => Set<TrainingEvidence>();
    public DbSet<TrainingNotification> TrainingNotifications => Set<TrainingNotification>();
    public DbSet<TrainingRetrainingSchedule> TrainingRetrainingSchedules => Set<TrainingRetrainingSchedule>();

    // === READ-ONLY ENTITIES FROM TENANTDB (Managed by AuthService) ===
    /// <summary>
    /// Read-only access to TenantUsers table for getting user profile information.
    /// This table is managed by AuthService - DO NOT modify records from this service.
    /// Excluded from migrations via ToTable with ExcludeFromMigrations option.
    /// </summary>
    public DbSet<TenantUser> TenantUsers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ========================================
        // EXCLUDE FROM MIGRATIONS - Products and Categories
        // ========================================
        modelBuilder.Entity<Product>().ToTable("Products", t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Category>().ToTable("Categories", t => t.ExcludeFromMigrations());

        // ========================================
        // BUSINESSSHARED ENTITIES - Configure without prefix (shared tables)
        // ========================================
        ConfigureTenantUser(modelBuilder);

        // ========================================
        // TRAININGGROUPCONDITION CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingGroupCondition>(entity =>
        {
            entity.HasIndex(e => e.TrainingGroupId);

            entity.HasOne(e => e.TrainingGroup)
                .WithMany(g => g.GroupConditions)
                .HasForeignKey(e => e.TrainingGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.Field).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Operator).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Value).HasMaxLength(500);
            entity.Property(e => e.ValueId).HasMaxLength(200);
            entity.Property(e => e.Logic).HasMaxLength(10).IsRequired();
        });

        // ========================================
        // TRAININGGROUPUSER CONFIGURATION (Polymorphic user-mapping table)
        // ========================================
        modelBuilder.Entity<TrainingGroupUser>(entity =>
        {
            // Polymorphic unique constraint: one user per entity + entity type
            entity.HasIndex(e => new { e.EntityId, e.UserId, e.EntityType }).IsUnique();
            entity.HasIndex(e => e.EntityId);
            entity.HasIndex(e => e.EntityCode);
            entity.HasIndex(e => e.EntityType);
            entity.HasIndex(e => e.TrainingGroupId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.DepartmentId);
            entity.HasIndex(e => e.RoleId);
            entity.HasIndex(e => e.LocationId);

            // Optional FK to TrainingGroup (only for EntityCode == "TrainingGroup")
            entity.HasOne(e => e.TrainingGroup)
                .WithMany(g => g.GroupUsers)
                .HasForeignKey(e => e.TrainingGroupId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            // Polymorphic columns
            entity.Property(e => e.EntityId).IsRequired();
            entity.Property(e => e.EntityCode).HasMaxLength(50).IsRequired().HasDefaultValue("TrainingGroup");
            entity.Property(e => e.EntityType).HasMaxLength(50).IsRequired().HasDefaultValue("Member");

            entity.Property(e => e.UserId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.UserName).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.LocationId).HasMaxLength(100);
            entity.Property(e => e.LocationName).HasMaxLength(200);
            entity.Property(e => e.DepartmentId).HasMaxLength(100);
            entity.Property(e => e.DepartmentName).HasMaxLength(200);
            entity.Property(e => e.RoleId).HasMaxLength(100);
            entity.Property(e => e.RoleName).HasMaxLength(200);
        });

        // ========================================
        // EXAM CONFIGURATION
        // ========================================
        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasIndex(e => e.ExamCode);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.TenantId);

            entity.Property(e => e.ExamCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.CategoryName).HasMaxLength(200);
            entity.Property(e => e.Functionality).HasMaxLength(200);
            entity.Property(e => e.Version).HasMaxLength(20);
            entity.Property(e => e.PassingPercentage).HasPrecision(5, 2);
            entity.Property(e => e.TotalPoints).HasPrecision(10, 2);
            entity.Property(e => e.ArchivedBy).HasMaxLength(100);
            entity.Property(e => e.ArchiveNotes).HasMaxLength(1000);
        });

        // ========================================
        // EXAMCATEGORY CONFIGURATION
        // ========================================
        modelBuilder.Entity<ExamCategory>(entity =>
        {
            entity.HasIndex(e => e.ExamId);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => new { e.ExamId, e.CategoryId, e.SubCategoryId });

            entity.HasOne(e => e.Exam)
                .WithMany(ex => ex.ExamCategories)
                .HasForeignKey(e => e.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.CategoryName).HasMaxLength(200);
            entity.Property(e => e.SubCategoryName).HasMaxLength(200);
        });

        // ========================================
        // EXAMQUESTION CONFIGURATION
        // ========================================
        modelBuilder.Entity<ExamQuestion>(entity =>
        {
            entity.HasIndex(e => e.ExamId);
            entity.HasIndex(e => new { e.ExamId, e.QuestionNumber });

            entity.HasOne(e => e.Exam)
                .WithMany(ex => ex.Questions)
                .HasForeignKey(e => e.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.QuestionText).HasMaxLength(5000).IsRequired();
            entity.Property(e => e.Explanation).HasMaxLength(2000);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.CorrectAnswer).HasMaxLength(1000);
            entity.Property(e => e.Points).HasPrecision(10, 2);
        });

        // ========================================
        // EXAMQUESTIONOPTION CONFIGURATION
        // ========================================
        modelBuilder.Entity<ExamQuestionOption>(entity =>
        {
            entity.HasIndex(e => e.ExamQuestionId);
            entity.HasIndex(e => new { e.ExamQuestionId, e.DisplayOrder });

            entity.HasOne(e => e.ExamQuestion)
                .WithMany(q => q.Options)
                .HasForeignKey(e => e.ExamQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.Text).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
        });

        // ========================================
        // EXAMQUESTIONMATCHINGITEM CONFIGURATION
        // ========================================
        modelBuilder.Entity<ExamQuestionMatchingItem>(entity =>
        {
            entity.HasIndex(e => e.ExamQuestionId);
            entity.HasIndex(e => new { e.ExamQuestionId, e.DisplayOrder });

            entity.HasOne(e => e.ExamQuestion)
                .WithMany(q => q.MatchingItems)
                .HasForeignKey(e => e.ExamQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.LeftText).HasMaxLength(1000).IsRequired();
            entity.Property(e => e.RightText).HasMaxLength(1000).IsRequired();
        });

        // ========================================
        // EXAMQUESTIONORDERITEM CONFIGURATION
        // ========================================
        modelBuilder.Entity<ExamQuestionOrderItem>(entity =>
        {
            entity.HasIndex(e => e.ExamQuestionId);
            entity.HasIndex(e => new { e.ExamQuestionId, e.CorrectPosition });

            entity.HasOne(e => e.ExamQuestion)
                .WithMany(q => q.OrderItems)
                .HasForeignKey(e => e.ExamQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.Text).HasMaxLength(2000).IsRequired();
        });

        // ========================================
        // TRAININGCATALOGUE CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingCatalogue>(entity =>
        {
            entity.HasIndex(e => e.Code);
            entity.HasIndex(e => e.TenantId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.ExamId);
            entity.HasIndex(e => e.ExternalClientId);
            entity.HasIndex(e => e.MeetingPlatformId);
            entity.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();

            entity.Property(e => e.Title).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Version).HasMaxLength(20);
            entity.Property(e => e.ExternalClientName).HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.Instructions).HasMaxLength(2000);
            entity.Property(e => e.CategoryName).HasMaxLength(200);
            entity.Property(e => e.SubCategories).HasMaxLength(1000);
            entity.Property(e => e.TrainingType).HasMaxLength(50);
            entity.Property(e => e.DeliveryMode).HasMaxLength(50);
            entity.Property(e => e.DurationUnit).HasMaxLength(20);
            entity.Property(e => e.MinimumTimeUnit).HasMaxLength(20);
            entity.Property(e => e.MeetingPlatformName).HasMaxLength(200);
            entity.Property(e => e.MeetingLink).HasMaxLength(500);
            entity.Property(e => e.DepartmentIds).HasMaxLength(4000);
            entity.Property(e => e.DepartmentNames).HasMaxLength(4000);
            entity.Property(e => e.LocationIds).HasMaxLength(4000);
            entity.Property(e => e.LocationNames).HasMaxLength(4000);
            entity.Property(e => e.AssignedUserIds).HasMaxLength(4000);
            entity.Property(e => e.AssignedUserNames).HasMaxLength(4000);
            entity.Property(e => e.TrainerIds).HasMaxLength(4000);
            entity.Property(e => e.TrainerNames).HasMaxLength(4000);
            entity.Property(e => e.ExamName).HasMaxLength(200);
            entity.Property(e => e.CertificationValidity).HasMaxLength(50);
            entity.Property(e => e.TrainingReviewerId).HasMaxLength(100);
            entity.Property(e => e.TrainingReviewerName).HasMaxLength(200);
            entity.Property(e => e.Tags).HasMaxLength(4000);
        });

        // ========================================
        // TRAININGCATALOGUEPREREQUISITE CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingCataloguePrerequisite>(entity =>
        {
            entity.HasIndex(e => e.TrainingCatalogueId);
            entity.HasIndex(e => new { e.TrainingCatalogueId, e.PrerequisiteTrainingId });

            entity.HasOne(e => e.TrainingCatalogue)
                .WithMany(t => t.Prerequisites)
                .HasForeignKey(e => e.TrainingCatalogueId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.PrerequisiteTitle).HasMaxLength(200);
            entity.Property(e => e.PrerequisiteCode).HasMaxLength(50);
        });

        // ========================================
        // TRAININGCATALOGUEMATERIAL CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingCatalogueMaterial>(entity =>
        {
            entity.HasIndex(e => e.TrainingCatalogueId);

            entity.HasOne(e => e.TrainingCatalogue)
                .WithMany(t => t.Materials)
                .HasForeignKey(e => e.TrainingCatalogueId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.FileName).HasMaxLength(500).IsRequired();
            entity.Property(e => e.FileType).HasMaxLength(100);
            entity.Property(e => e.MaterialCategory).HasMaxLength(100);
            entity.Property(e => e.StorageUrl).HasMaxLength(1000);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.MandatoryOption).HasMaxLength(20);
        });

        // ========================================
        // CLASSROOMATTENDANCE CONFIGURATION
        // ========================================
        // Use NoAction on both FKs to avoid multiple cascade paths from ClassroomSessions:
        //   ClassroomSessions → ClassroomSessionParticipants → ClassroomAttendances  (path 1)
        //   ClassroomSessions → ClassroomAttendances                                  (path 2)
        modelBuilder.Entity<ClassroomAttendance>(entity =>
        {
            entity.HasOne(e => e.Session)
                .WithMany(s => s.AttendanceRecords)
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Participant)
                .WithMany()
                .HasForeignKey(e => e.ParticipantId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // TRAININGASSIGNMENT CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingAssignment>(entity =>
        {
            entity.HasIndex(e => e.TenantId);
            entity.HasIndex(e => e.TypeId).HasFilter("[TypeId] IS NOT NULL");
            entity.HasIndex(e => e.AssignedToUserId).HasFilter("[AssignedToUserId] IS NOT NULL");
            entity.HasIndex(e => e.AssignedToGroupId).HasFilter("[AssignedToGroupId] IS NOT NULL");
            entity.HasIndex(e => e.AssignedToDepartmentId).HasFilter("[AssignedToDepartmentId] IS NOT NULL");
            entity.HasIndex(e => e.AssignedToRoleId).HasFilter("[AssignedToRoleId] IS NOT NULL");
            entity.HasIndex(e => e.AssignedToPlantId).HasFilter("[AssignedToPlantId] IS NOT NULL");
            entity.HasIndex(e => e.AssignedToOrganizationId).HasFilter("[AssignedToOrganizationId] IS NOT NULL");
            entity.HasIndex(e => new { e.IsActive, e.AssignmentLevel });

            entity.Property(e => e.AssignmentLevel).HasMaxLength(20).IsRequired();
            entity.Property(e => e.TrainingType).HasMaxLength(20).IsRequired();
            entity.Property(e => e.AssignedToUserId).HasMaxLength(100);
            entity.Property(e => e.AssignedToDepartmentId).HasMaxLength(100);
            entity.Property(e => e.AssignedToRoleId).HasMaxLength(100);
            entity.Property(e => e.AssignedToPlantId).HasMaxLength(100);
            entity.Property(e => e.AssignedToOrganizationId).HasMaxLength(100);
            entity.Property(e => e.Priority).HasMaxLength(10);
            entity.Property(e => e.AssignedByUserId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Remarks).HasMaxLength(1000);
        });

        // ========================================
        // TRAININGASSIGNMENTVERSION CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingAssignmentVersion>(entity =>
        {
            entity.HasIndex(e => new { e.AssignmentId, e.VersionNumber });

            entity.HasOne(e => e.Assignment)
                .WithMany(a => a.Versions)
                .HasForeignKey(e => e.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.ChangeType).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ChangedByUserId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ChangeReason).HasMaxLength(500);
        });

        // ========================================
        // TRAININGASSIGNMENTCHANGELOG CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingAssignmentChangeLog>(entity =>
        {
            entity.HasOne(e => e.Version)
                .WithMany(v => v.ChangeLogs)
                .HasForeignKey(e => e.VersionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.FieldName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.OldValue).HasMaxLength(1000);
            entity.Property(e => e.NewValue).HasMaxLength(1000);
        });

        // ========================================
        // USERTRAININGRECORD CONFIGURATION
        // ========================================
        modelBuilder.Entity<UserTrainingRecord>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.Status }).IncludeProperties(e => new { e.TrainingCourseId, e.CompletedAt });
            entity.HasIndex(e => new { e.TrainingCourseId, e.IsActive });
            entity.HasIndex(e => e.ValidUntil).HasFilter("[ValidUntil] IS NOT NULL AND [IsActive] = 1");
            entity.HasIndex(e => e.DueDate).HasFilter("[DueDate] IS NOT NULL AND [Status] <> 'Completed' AND [Status] <> 'Cancelled' AND [Status] <> 'Waived'");
            entity.HasIndex(e => e.PreviousRecordId).HasFilter("[PreviousRecordId] IS NOT NULL");

            entity.HasOne(e => e.PreviousRecord)
                .WithMany()
                .HasForeignKey(e => e.PreviousRecordId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            entity.Property(e => e.UserId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.UserName).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Department).HasMaxLength(200);
            entity.Property(e => e.Role).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ResultStatus).HasMaxLength(20);
            entity.Property(e => e.Score).HasPrecision(5, 2);
            entity.Property(e => e.ActionComments).HasMaxLength(2000);
            entity.Property(e => e.ActionSignature).HasMaxLength(500);
        });

        // ========================================
        // USERTRAININGRECORDASSIGNMENTMAP CONFIGURATION
        // ========================================
        modelBuilder.Entity<UserTrainingRecordAssignmentMap>(entity =>
        {
            entity.HasIndex(e => e.AssignmentId);
            entity.HasIndex(e => e.SourceCurriculumId).HasFilter("[SourceCurriculumId] IS NOT NULL");
            entity.HasIndex(e => new { e.RecordId, e.AssignmentId, e.SourceCurriculumId }).IsUnique();

            entity.HasOne(e => e.Record)
                .WithMany(r => r.AssignmentMaps)
                .HasForeignKey(e => e.RecordId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Assignment)
                .WithMany(a => a.RecordMaps)
                .HasForeignKey(e => e.AssignmentId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // ========================================
        // USERCURRICULUMPROGRESS CONFIGURATION
        // ========================================
        modelBuilder.Entity<UserCurriculumProgress>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.Status });
            entity.HasIndex(e => e.CurriculumId);
            entity.HasIndex(e => new { e.UserId, e.AssignmentId, e.CurriculumId }).IsUnique();

            entity.HasOne(e => e.Assignment)
                .WithMany(a => a.CurriculumProgressEntries)
                .HasForeignKey(e => e.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.UserId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
            entity.Property(e => e.OverallPercentage).HasPrecision(5, 2);
        });

        // ========================================
        // TRAININGEVIDENCE CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingEvidence>(entity =>
        {
            entity.HasIndex(e => e.RecordId);

            entity.HasOne(e => e.Record)
                .WithMany(r => r.Evidence)
                .HasForeignKey(e => e.RecordId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.EvidenceType).HasMaxLength(20).IsRequired();
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.MimeType).HasMaxLength(100);
            entity.Property(e => e.CertificateNumber).HasMaxLength(100);
            entity.Property(e => e.IssuedBy).HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.VerifiedByUserId).HasMaxLength(100);
        });

        // ========================================
        // TRAININGNOTIFICATION CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingNotification>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.Status }).IncludeProperties(e => new { e.NotificationType, e.CreatedAt });
            entity.HasIndex(e => e.AssignmentId).HasFilter("[AssignmentId] IS NOT NULL");
            entity.HasIndex(e => new { e.Status, e.ScheduledAt }).HasFilter("[Status] IN ('Pending','Queued')");

            entity.HasOne(e => e.Assignment)
                .WithMany(a => a.Notifications)
                .HasForeignKey(e => e.AssignmentId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Record)
                .WithMany()
                .HasForeignKey(e => e.RecordId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            entity.Property(e => e.UserId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.NotificationType).HasMaxLength(30).IsRequired();
            entity.Property(e => e.NotificationChannel).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(15).IsRequired();
            entity.Property(e => e.FailureReason).HasMaxLength(500);
        });

        // ========================================
        // TRAININGRETRAININGSCHEDULE CONFIGURATION
        // ========================================
        modelBuilder.Entity<TrainingRetrainingSchedule>(entity =>
        {
            entity.HasIndex(e => new { e.Status, e.ScheduledRetrainingDate }).HasFilter("[Status] = 'Scheduled'");
            entity.HasIndex(e => new { e.UserId, e.TrainingCourseId });

            entity.HasOne(e => e.OriginalRecord)
                .WithMany()
                .HasForeignKey(e => e.OriginalRecordId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.OriginalAssignment)
                .WithMany()
                .HasForeignKey(e => e.OriginalAssignmentId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.Property(e => e.UserId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(15).IsRequired();
            entity.Property(e => e.ErrorMessage).HasMaxLength(500);
        });

        // Apply configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // ========================================
        // TABLE NAME PREFIX - Training Service entities get "tr_" prefix
        // ========================================
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var tableName = entityType.GetTableName();
            if (!string.IsNullOrEmpty(tableName))
            {
                // Business Template entities get "tr_" prefix
                if (entityType.ClrType.Namespace?.Contains("QcMetric.Training.Domain.Entities") == true)
                {
                    if (!tableName.StartsWith("tr_"))
                    {
                        entityType.SetTableName($"tr_{tableName}");
                      }
                  }
              }
          }

        // ========================================
        // GLOBAL QUERY FILTERS - DYNAMIC PER-QUERY EVALUATION
        // ========================================
        // CRITICAL: Query filters must reference TenantContext dynamically (not capture a constant value)
        // so they are evaluated PER QUERY, not once at startup.
        //
        // This ensures:
        // 1. TenantId is evaluated from the CURRENT request's TenantContext
        // 2. PlantLocationId is evaluated from the CURRENT request's TenantContext
        // 3. Soft delete filter applies to all queries by default
        //
        // To bypass filters (e.g., Recycle Bin, admin views):
        // - Use .IgnoreQueryFilters() to bypass ALL filters
        // - Then manually re-apply tenant/location filters for security
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity<Guid>).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(ApplicationDbContext)
                    .GetMethod(nameof(GetEntityFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                    ?.MakeGenericMethod(entityType.ClrType);

                if (method != null)
                {
                    var filter = method.Invoke(null, new object[] { this });
                    entityType.SetQueryFilter((LambdaExpression)filter!);
                }
            }
        }
    }

    /// <summary>
    /// Creates a dynamic query filter that evaluates per-query (not per-DbContext creation).
    /// This ensures TenantId and PlantLocationId are read from the CURRENT request's TenantContext.
    /// 
    /// IMPORTANT: This applies soft delete, tenant, and location filters globally.
    /// When you need deleted records (Recycle Bin, admin views):
    /// - Use .IgnoreQueryFilters() to bypass ALL filters
    /// - Then manually re-apply tenant/location filters for security
    /// - This gives you control over IsDeleted while maintaining tenant isolation
    /// </summary>
    private static LambdaExpression GetEntityFilter<TEntity>(ApplicationDbContext context) where TEntity : BaseEntity<Guid>
    {
        Expression<Func<TEntity, bool>> filter = e =>
            // Soft delete filter - exclude deleted records by default
            !e.IsDeleted &&
            // Tenant filter - dynamically evaluated per query
            e.TenantId == context._tenantAccessor.TenantContext!.TenantId &&
            // Location filter - dynamically evaluated per query
            // If PlantLocationId is null/empty, this part evaluates to true (show all)
            // If PlantLocationId has a value, only show records for that location
            (string.IsNullOrEmpty(context._tenantAccessor.TenantContext!.PlantLocationId) ||
             e.PlantLocationId == context._tenantAccessor.TenantContext!.PlantLocationId);

        return filter;
    }

    /// <summary>
    /// Override SaveChangesAsync to automatically set audit fields and tenant information
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Apply audit information to entities
            var tenantContext = _tenantAccessor.TenantContext 
                ?? throw new InvalidOperationException("Tenant context is required for save operations");

            var utcNow = DateTime.UtcNow;
            var userId = tenantContext.UserId ?? "system";

            foreach (var entry in ChangeTracker.Entries<BaseEntity<Guid>>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        // Set tenant information for new entities
                        entry.Entity.TenantId = tenantContext.TenantId ?? string.Empty;
                        entry.Entity.PlantLocationId = tenantContext.PlantLocationId ?? string.Empty;
                        entry.Entity.CreatedAt = utcNow;
                        entry.Entity.CreatedBy = userId;
                        break;

                    case EntityState.Modified:
                        // Update audit info for modified entities
                        entry.Entity.UpdatedAt = utcNow;
                        entry.Entity.UpdatedBy = userId;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Log detailed information about the failed save operation
            var errorMessage = BuildDbUpdateExceptionMessage(ex);
            throw new InvalidOperationException(errorMessage, ex);
        }
        catch (Exception ex)
        {
            // Log general exceptions
            var errorMessage = $"Error saving changes to database. TenantId: {_tenantAccessor.TenantContext?.TenantId ?? "Unknown"}, " +
                             $"PlantLocationId: {_tenantAccessor.TenantContext?.PlantLocationId ?? "Unknown"}";
            throw new InvalidOperationException(errorMessage, ex);
        }
    }

    private string BuildDbUpdateExceptionMessage(DbUpdateException ex)
    {
        var errorMessages = new System.Text.StringBuilder();
        errorMessages.AppendLine($"Database Update Exception occurred.");
        errorMessages.AppendLine($"TenantId: {_tenantAccessor.TenantContext?.TenantId ?? "Unknown"}");
        errorMessages.AppendLine($"PlantLocationId: {_tenantAccessor.TenantContext?.PlantLocationId ?? "Unknown"}");
        errorMessages.AppendLine($"UserId: {_tenantAccessor.TenantContext?.UserId ?? "Unknown"}");
        errorMessages.AppendLine();

        // Get details about failed entities
        if (ex.Entries?.Any() == true)
        {
            errorMessages.AppendLine("Failed Entities:");
            foreach (var entry in ex.Entries)
            {
                errorMessages.AppendLine($"  - Entity: {entry.Entity.GetType().Name}");
                errorMessages.AppendLine($"    State: {entry.State}");
            }
        }

        // Add inner exception details
        if (ex.InnerException != null)
        {
            errorMessages.AppendLine();
            errorMessages.AppendLine("Inner Exception:");
            errorMessages.AppendLine($"  Message: {ex.InnerException.Message}");

            // SQL Server specific error details
            if (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx)
            {
                errorMessages.AppendLine($"  SQL Error Number: {sqlEx.Number}");
                errorMessages.AppendLine($"  SQL State: {sqlEx.State}");

                // Common SQL Server error codes
                switch (sqlEx.Number)
                {
                    case 2601: // Duplicate key
                    case 2627:
                        errorMessages.AppendLine("  Error Type: DUPLICATE KEY - A record with this unique value already exists");
                        break;
                    case 547: // Foreign key violation
                        errorMessages.AppendLine("  Error Type: FOREIGN KEY VIOLATION - Referenced entity does not exist or is being deleted");
                        break;
                    case 515: // Cannot insert null
                        errorMessages.AppendLine("  Error Type: NULL VALUE - Cannot insert NULL into a required column");
                        break;
                    case 8152: // String truncation
                        errorMessages.AppendLine("  Error Type: STRING TRUNCATION - Value is too long for the column");
                        break;
                    case 245: // Type conversion
                        errorMessages.AppendLine("  Error Type: TYPE CONVERSION - Failed to convert data type");
                        break;
                    case -2: // Timeout
                        errorMessages.AppendLine("  Error Type: TIMEOUT - Operation timed out");
                        break;
                }
            }
        }

        return errorMessages.ToString();
    }

    /// <summary>
    /// Configures the TenantUser entity for read-only access.
    /// This table is managed by AuthService's TenantDbContext - we only read from it.
    /// ExcludeFromMigrations prevents EF from creating/modifying this table in QcMetric.Training migrations.
    /// </summary>
    private static void ConfigureTenantUser(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TenantUser>();

        // ExcludeFromMigrations - table is managed by AuthService
        entity.ToTable("TenantUsers", t => t.ExcludeFromMigrations());
        entity.HasKey(u => u.Id);
        
        // Indexes for common queries
        entity.HasIndex(u => u.TenantId);
        entity.HasIndex(u => u.Email);
        entity.HasIndex(u => u.IsActive);
        entity.HasIndex(u => u.LastLoginAt);
        entity.HasIndex(u => u.PrimaryLocationId);
        entity.HasIndex(u => new { u.TenantId, u.Email }).IsUnique();
        entity.HasIndex(u => new { u.TenantId, u.IsActive });
        
        // Properties - Name fields
        entity.Property(u => u.FirstName).HasMaxLength(100);
        entity.Property(u => u.MiddleName).HasMaxLength(100);
        entity.Property(u => u.LastName).HasMaxLength(100);
        entity.Property(u => u.UserName).HasMaxLength(100);
        
        // Properties - Contact information
        entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
        entity.Property(u => u.PhoneNumber).HasMaxLength(20);
        entity.Property(u => u.ProfilePictureUrl).HasMaxLength(500);
        
        // Properties - Preferences
        entity.Property(u => u.TimeZone).HasMaxLength(100);
        entity.Property(u => u.Locale).HasMaxLength(10);
        
        // Properties - Custom fields
        entity.Property(u => u.CustomCol1).HasMaxLength(500);
        entity.Property(u => u.CustomCol2).HasMaxLength(500);
        entity.Property(u => u.CustomCol3).HasMaxLength(500);
        
        // Properties - Metadata
        entity.Property(u => u.Metadata).HasMaxLength(4000);
        
        // Properties - Audit fields
        entity.Property(u => u.CreatedBy);
        entity.Property(u => u.UpdatedBy);
    }
}
