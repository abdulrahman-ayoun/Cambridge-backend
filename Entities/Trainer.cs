using Cambridge.Api.Enums;

namespace Cambridge.Api.Entities;

public sealed class Trainer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int TrainingCenterId { get; set; }
    public TrainingCenter TrainingCenter { get; set; } = null!;
    public AccreditationStatus AccreditationStatus { get; set; }
    public DateOnly AccreditationDate { get; set; }
    public ICollection<Course> Courses { get; } = new List<Course>();
}
