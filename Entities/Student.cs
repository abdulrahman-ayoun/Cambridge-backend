
namespace Cambridge.Api.Entities;

public sealed class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int TrainingCenterId { get; set; }
    public TrainingCenter TrainingCenter { get; set; } = null!;
    public ICollection<Certificate> Certificates { get; } = new List<Certificate>();
}
