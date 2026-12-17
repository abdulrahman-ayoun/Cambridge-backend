
namespace Cambridge.Api.Entities;

public sealed class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal TrainingHours { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int TrainingCenterId { get; set; }
    public TrainingCenter TrainingCenter { get; set; } = null!;
    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; } = null!;
    public ICollection<CertificateRequest> CertificateRequests { get; } = new List<CertificateRequest>();
}
