
namespace Cambridge.Api.Entities;

public sealed class CertificateRequest
{
    public int Id { get; set; }
    public DateTime RequestedAt { get; set; }
    public int TrainingCenterId { get; set; }
    public TrainingCenter TrainingCenter { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public ICollection<Certificate> Certificates { get; } = new List<Certificate>();
}
