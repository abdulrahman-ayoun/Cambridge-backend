namespace Cambridge.Api.DTOs;

public sealed record HealthDto(string Message);
public sealed record CenterSummaryDto(int Id, string Name, int TrainerCount, int StudentCount, int CourseCount);
public sealed record DatabaseSummaryDto(
    int TrainingCenters,
    int Trainers,
    int Students,
    int Courses,
    int CertificateRequests,
    int Certificates,
    int CertificateStatusHistories,
    int PointsConfigurations);
