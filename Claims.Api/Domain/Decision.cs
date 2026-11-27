namespace Claims.Api.Domain;

public class Decision
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClaimId { get; set; }

    public bool Approved { get; set; }
    public decimal? ApprovedAmount { get; set; }
    public string Reason { get; set; } = string.Empty;

    public string DecidedBy { get; set; } = string.Empty;
    public DateTime DecidedAt { get; set; } = DateTime.UtcNow;
}