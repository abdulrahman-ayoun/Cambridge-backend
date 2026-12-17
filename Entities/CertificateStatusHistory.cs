using Cambridge.Api.Enums;

namespace Cambridge.Api.Entities;

public sealed class CertificateStatusHistory
{
    public int Id { get; set; }
    public ActorType ActorType { get; set; }
    public CertificateStatus PreviousStatus { get; set; }
    public CertificateStatus NewStatus { get; set; }
    public DateTime ChangedAt { get; set; }
    public int CertificateId { get; set; }
    public Certificate Certificate { get; set; } = null!;
}
