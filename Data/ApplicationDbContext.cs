using Cambridge.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cambridge.Api.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<TrainingCenter> TrainingCenters => Set<TrainingCenter>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CertificateRequest> CertificateRequests => Set<CertificateRequest>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
    public DbSet<CertificateStatusHistory> CertificateStatusHistories => Set<CertificateStatusHistory>();
    public DbSet<PointsConfiguration> PointsConfigurations => Set<PointsConfiguration>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<TrainingCenter>().Property(x => x.Name).HasMaxLength(180);
        model.Entity<TrainingCenter>().Property(x => x.Location).HasMaxLength(180);
        model.Entity<TrainingCenter>().Property(x => x.Description).HasMaxLength(2000);
        model.Entity<TrainingCenter>().Property(x => x.AccreditationStatus).HasConversion<string>().HasMaxLength(32);
        model.Entity<Trainer>().Property(x => x.Name).HasMaxLength(180);
        model.Entity<Trainer>().Property(x => x.Specialization).HasMaxLength(180);
        model.Entity<Trainer>().HasOne(x => x.TrainingCenter).WithMany(x => x.Trainers)
            .HasForeignKey(x => x.TrainingCenterId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Trainer>().Property(x => x.AccreditationStatus).HasConversion<string>().HasMaxLength(32);
        model.Entity<Student>().Property(x => x.FullName).HasMaxLength(180);
        model.Entity<Student>().Property(x => x.Email).HasMaxLength(254);
        model.Entity<Student>().Property(x => x.Phone).HasMaxLength(40);
        model.Entity<Student>().HasOne(x => x.TrainingCenter).WithMany(x => x.Students)
            .HasForeignKey(x => x.TrainingCenterId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Course>().Property(x => x.Title).HasMaxLength(180);
        model.Entity<Course>().Property(x => x.Description).HasMaxLength(2000);
        model.Entity<Course>().Property(x => x.TrainingHours).HasPrecision(12, 2);
        model.Entity<Course>().HasOne(x => x.TrainingCenter).WithMany(x => x.Courses)
            .HasForeignKey(x => x.TrainingCenterId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Course>().HasOne(x => x.Trainer).WithMany(x => x.Courses)
            .HasForeignKey(x => x.TrainerId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CertificateRequest>().Property(x => x.RequestedAt).HasColumnType("timestamp with time zone");
        model.Entity<CertificateRequest>().HasOne(x => x.TrainingCenter).WithMany(x => x.CertificateRequests)
            .HasForeignKey(x => x.TrainingCenterId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CertificateRequest>().HasOne(x => x.Course).WithMany(x => x.CertificateRequests)
            .HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Certificate>().Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        model.Entity<Certificate>().Property(x => x.CreatedAt).HasColumnType("timestamp with time zone");
        model.Entity<Certificate>().HasOne(x => x.CertificateRequest).WithMany(x => x.Certificates)
            .HasForeignKey(x => x.CertificateRequestId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Certificate>().HasOne(x => x.Student).WithMany(x => x.Certificates)
            .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CertificateStatusHistory>().Property(x => x.ActorType).HasConversion<string>().HasMaxLength(32);
        model.Entity<CertificateStatusHistory>().Property(x => x.PreviousStatus).HasConversion<string>().HasMaxLength(32);
        model.Entity<CertificateStatusHistory>().Property(x => x.NewStatus).HasConversion<string>().HasMaxLength(32);
        model.Entity<CertificateStatusHistory>().Property(x => x.ChangedAt).HasColumnType("timestamp with time zone");
        model.Entity<CertificateStatusHistory>().HasOne(x => x.Certificate).WithMany(x => x.CertificateStatusHistories)
            .HasForeignKey(x => x.CertificateId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<PointsConfiguration>().Property(x => x.CertificateWeight).HasPrecision(12, 2);
        model.Entity<PointsConfiguration>().Property(x => x.HourWeight).HasPrecision(12, 2);

        model.Entity<Certificate>().HasIndex(x => new { x.CertificateRequestId, x.StudentId }).IsUnique();
        model.Entity<PointsConfiguration>().Property(x => x.Id).ValueGeneratedNever();
        model.Entity<TrainingCenter>().ToTable(t => t.HasCheckConstraint("CK_TrainingCenter_AccreditationStatus",
            "\"AccreditationStatus\" IN ('Active', 'Inactive')"));
        model.Entity<Trainer>().ToTable(t => t.HasCheckConstraint("CK_Trainer_AccreditationStatus",
            "\"AccreditationStatus\" IN ('Active', 'Inactive')"));
        model.Entity<Certificate>().ToTable(t => t.HasCheckConstraint("CK_Certificate_Status",
            "\"Status\" IN ('Submitted', 'Received', 'Preparing', 'ReadyForCollection', 'Collected', 'Completed')"));
        model.Entity<CertificateStatusHistory>().ToTable(t => t.HasCheckConstraint("CK_CertificateStatusHistory_ActorType",
            "\"ActorType\" IN ('Admin', 'TrainingCenter')"));
        model.Entity<CertificateStatusHistory>().ToTable(t => t.HasCheckConstraint("CK_CertificateStatusHistory_PreviousStatus",
            "\"PreviousStatus\" IN ('Submitted', 'Received', 'Preparing', 'ReadyForCollection', 'Collected', 'Completed')"));
        model.Entity<CertificateStatusHistory>().ToTable(t => t.HasCheckConstraint("CK_CertificateStatusHistory_NewStatus",
            "\"NewStatus\" IN ('Submitted', 'Received', 'Preparing', 'ReadyForCollection', 'Collected', 'Completed')"));
        model.Entity<Course>().ToTable(t => t.HasCheckConstraint("CK_Course_Hours",
            "\"TrainingHours\" > 0"));
        model.Entity<Course>().ToTable(t => t.HasCheckConstraint("CK_Course_Dates",
            "\"EndDate\" >= \"StartDate\""));
        model.Entity<PointsConfiguration>().ToTable(t => t.HasCheckConstraint("CK_PointsConfiguration_Singleton",
            "\"Id\" = 1"));
        model.Entity<PointsConfiguration>().ToTable(t => t.HasCheckConstraint("CK_PointsConfiguration_Weights",
            "\"CertificateWeight\" >= 0 AND \"HourWeight\" >= 0"));
    }
}
