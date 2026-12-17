using Cambridge.Api.Enums;

namespace Cambridge.Api.Entities;

public sealed class TrainingCenter
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public AccreditationStatus AccreditationStatus { get; set; }
    public DateOnly AccreditationDate { get; set; }
    public ICollection<Trainer> Trainers { get; } = new List<Trainer>();
    public ICollection<Student> Students { get; } = new List<Student>();
    public ICollection<Course> Courses { get; } = new List<Course>();
    public ICollection<CertificateRequest> CertificateRequests { get; } = new List<CertificateRequest>();
}
