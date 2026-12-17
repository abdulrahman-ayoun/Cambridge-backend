using Cambridge.Api.Enums;

namespace Cambridge.Api.Entities;

public sealed class Certificate
{
    public int Id { get; set; }
    public CertificateStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CertificateRequestId { get; set; }
    public CertificateRequest CertificateRequest { get; set; } = null!;
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public ICollection<CertificateStatusHistory> CertificateStatusHistories { get; } = new List<CertificateStatusHistory>();
}
