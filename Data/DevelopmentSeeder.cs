using Cambridge.Api.Entities;
using Cambridge.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cambridge.Api.Data;

// Only registered and invoked when the application runs in Development.
public sealed class DevelopmentSeeder(ApplicationDbContext db)
{
    public async Task SeedAsync()
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        // Serialize simultaneous development launches until commit or rollback.
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(508006)");
        if (await db.TrainingCenters.AnyAsync() ||
            await db.Trainers.AnyAsync() ||
            await db.Students.AnyAsync() ||
            await db.Courses.AnyAsync() ||
            await db.CertificateRequests.AnyAsync() ||
            await db.Certificates.AnyAsync() ||
            await db.CertificateStatusHistories.AnyAsync() ||
            await db.PointsConfigurations.AnyAsync())
        {
            await transaction.CommitAsync();
            return;
        }

        var center1 = new TrainingCenter
        {
            Name = "Riverside Learning Hub",
            Location = "Riverside City",
            Description = "Classroom and lab spaces for business and IT short courses.",
            AccreditationDate = new(2023, 3, 15),
            AccreditationStatus = AccreditationStatus.Active
        };
        var center2 = new TrainingCenter
        {
            Name = "Northgate Skills Academy",
            Location = "Northgate",
            Description = "Hands-on vocational programs in electronics and design.",
            AccreditationDate = new(2022, 9, 1),
            AccreditationStatus = AccreditationStatus.Active
        };
        var center3 = new TrainingCenter
        {
            Name = "Harbor Point Training Center",
            Location = "Harbor Point",
            Description = "Customer service and communication workshops for professionals.",
            AccreditationDate = new(2020, 5, 20),
            AccreditationStatus = AccreditationStatus.Inactive
        };
        var center4 = new TrainingCenter
        {
            Name = "Maple Grove Institute",
            Location = "Maple Grove",
            Description = "Evening courses in management, leadership, and project planning.",
            AccreditationDate = new(2024, 1, 10),
            AccreditationStatus = AccreditationStatus.Active
        };
        var center5 = new TrainingCenter
        {
            Name = "Summit Tech Campus",
            Location = "Summit Valley",
            Description = "Coding bootcamps and digital skills labs with modern equipment.",
            AccreditationDate = new(2021, 11, 30),
            AccreditationStatus = AccreditationStatus.Active
        };
        var center7 = new TrainingCenter
        {
            Name = "Eastbridge Learning Studio",
            Location = "Eastbridge",
            Description = "Small-group training in languages and workplace communication.",
            AccreditationDate = new(2023, 10, 5),
            AccreditationStatus = AccreditationStatus.Active
        };
        var trainer1 = new Trainer
        {
            Name = "Alex Morgan",
            Specialization = "Technology and Digital Skills",
            TrainingCenter = center5,
            AccreditationDate = new(2022, 2, 14),
            AccreditationStatus = AccreditationStatus.Active
        };
        var trainer2 = new Trainer
        {
            Name = "Sarah Lee",
            Specialization = "Communication Skills",
            TrainingCenter = center7,
            AccreditationDate = new(2023, 6, 1),
            AccreditationStatus = AccreditationStatus.Active
        };
        var trainer3 = new Trainer
        {
            Name = "Daniel Smith",
            Specialization = "Business and Management",
            TrainingCenter = center4,
            AccreditationDate = new(2024, 2, 20),
            AccreditationStatus = AccreditationStatus.Active
        };
        var trainer4 = new Trainer
        {
            Name = "Layla Khoury",
            Specialization = "Electronics and Design",
            TrainingCenter = center2,
            AccreditationDate = new(2021, 9, 12),
            AccreditationStatus = AccreditationStatus.Active
        };
        var trainer5 = new Trainer
        {
            Name = "Tom Becker",
            Specialization = "Project Planning",
            TrainingCenter = center1,
            AccreditationDate = new(2023, 1, 25),
            AccreditationStatus = AccreditationStatus.Active
        };
        var trainer7 = new Trainer
        {
            Name = "Omar Reyes",
            Specialization = "Customer Service",
            TrainingCenter = center3,
            AccreditationDate = new(2021, 3, 9),
            AccreditationStatus = AccreditationStatus.Active
        };
        var trainer9 = new Trainer
        {
            Name = "Ethan Walsh",
            Specialization = "Web Development",
            TrainingCenter = center5,
            AccreditationDate = new(2019, 12, 3),
            AccreditationStatus = AccreditationStatus.Inactive
        };
        var student1 = new Student
        {
            FullName = "Lina Reed",
            Phone = "+1 202 555 0100",
            Email = "lina.reed@example.org",
            TrainingCenter = center1
        };
        var student2 = new Student
        {
            FullName = "Adam Dale",
            Phone = "+1 202 555 0101",
            Email = "adam.dale@example.org",
            TrainingCenter = center1
        };
        var student3 = new Student
        {
            FullName = "Sami Lane",
            Phone = "+1 202 555 0102",
            Email = "sami.lane@example.org",
            TrainingCenter = center2
        };
        var student4 = new Student
        {
            FullName = "Noor Wells",
            Phone = "+1 202 555 0103",
            Email = "noor.wells@example.org",
            TrainingCenter = center3
        };
        var student5 = new Student
        {
            FullName = "Bella Frost",
            Phone = "+1 202 555 0104",
            Email = "bella.frost@example.org",
            TrainingCenter = center4
        };
        var student6 = new Student
        {
            FullName = "Ian Moss",
            Phone = "+1 202 555 0105",
            Email = "ian.moss@example.org",
            TrainingCenter = center5
        };
        var student7 = new Student
        {
            FullName = "Dana Ford",
            Phone = "+1 202 555 0106",
            Email = "dana.ford@example.org",
            TrainingCenter = center5
        };
        var student8 = new Student
        {
            FullName = "Rami Hart",
            Phone = "+1 202 555 0107",
            Email = "rami.hart@example.org",
            TrainingCenter = center2
        };
        var student9 = new Student
        {
            FullName = "Tara West",
            Phone = "+1 202 555 0108",
            Email = "tara.west@example.org",
            TrainingCenter = center7
        };
        var student10 = new Student
        {
            FullName = "Ava Gray",
            Phone = "+1 202 555 0109",
            Email = "ava.gray@example.org",
            TrainingCenter = center4
        };
        var course1 = new Course
        {
            Title = "Project Planning",
            Description = "Practical exercises in project planning.",
            TrainingHours = 8m,
            StartDate = new(2025, 1, 10),
            EndDate = new(2025, 1, 14),
            TrainingCenter = center1,
            Trainer = trainer5
        };
        var course2 = new Course
        {
            Title = "Circuit Design",
            Description = "Practical exercises in circuit design.",
            TrainingHours = 9m,
            StartDate = new(2025, 2, 10),
            EndDate = new(2025, 2, 14),
            TrainingCenter = center2,
            Trainer = trainer4
        };
        var course3 = new Course
        {
            Title = "Customer Care",
            Description = "Practical exercises in customer care.",
            TrainingHours = 10m,
            StartDate = new(2025, 3, 10),
            EndDate = new(2025, 3, 14),
            TrainingCenter = center3,
            Trainer = trainer7
        };
        var course4 = new Course
        {
            Title = "Team Leadership",
            Description = "Practical exercises in team leadership.",
            TrainingHours = 11m,
            StartDate = new(2025, 4, 10),
            EndDate = new(2025, 4, 14),
            TrainingCenter = center4,
            Trainer = trainer3
        };
        var course5 = new Course
        {
            Title = "Digital Skills",
            Description = "Practical exercises in digital skills.",
            TrainingHours = 12m,
            StartDate = new(2025, 5, 10),
            EndDate = new(2025, 5, 14),
            TrainingCenter = center5,
            Trainer = trainer1
        };
        var course6 = new Course
        {
            Title = "Web Development",
            Description = "Practical exercises in web development.",
            TrainingHours = 13m,
            StartDate = new(2025, 6, 10),
            EndDate = new(2025, 6, 14),
            TrainingCenter = center5,
            Trainer = trainer9
        };
        var course7 = new Course
        {
            Title = "Presentation Skills",
            Description = "Practical exercises in presentation skills.",
            TrainingHours = 14m,
            StartDate = new(2025, 7, 10),
            EndDate = new(2025, 7, 14),
            TrainingCenter = center7,
            Trainer = trainer2
        };
        db.Students.AddRange(student1, student2, student3, student4, student5, student6, student7, student8, student9, student10);
        db.Courses.AddRange(course1, course2, course3, course4, course5, course6, course7);
        db.PointsConfigurations.Add(new PointsConfiguration { Id = 1, CertificateWeight = 10, HourWeight = 1 });

        // Three independent historical examples; no live workflow runs here.
        var date = new DateTime(2025, 10, 1, 9, 0, 0, DateTimeKind.Utc);
        AddSample(course1, date, (student1, 5), (student2, 4));
        AddSample(course2, date.AddDays(7), (student3, 3), (student8, 2));
        AddSample(course5, date.AddDays(14), (student6, 1), (student7, 0));
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private void AddSample(Course course, DateTime requestedAt, params (Student Student, int Changes)[] samples)
    {
        var request = new CertificateRequest { TrainingCenter = course.TrainingCenter, Course = course, RequestedAt = requestedAt };
        db.CertificateRequests.Add(request);
        CertificateStatus[] stages = [CertificateStatus.Submitted, CertificateStatus.Received,
            CertificateStatus.Preparing, CertificateStatus.ReadyForCollection, CertificateStatus.Collected, CertificateStatus.Completed];
        foreach (var (student, changes) in samples)
        {
            var certificate = new Certificate { Student = student, CertificateRequest = request,
                CreatedAt = requestedAt, Status = stages[changes] };
            db.Certificates.Add(certificate);
            for (int i = 1; i <= changes; i++)
            {
                db.CertificateStatusHistories.Add(new CertificateStatusHistory
                {
                    Certificate = certificate, PreviousStatus = stages[i - 1], NewStatus = stages[i],
                    ActorType = stages[i] == CertificateStatus.Collected ? ActorType.TrainingCenter : ActorType.Admin,
                    ChangedAt = requestedAt.AddHours(i)
                });
            }
        }
    }
}
