namespace Claims.Api.Domain;

public class InfoRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClaimId { get; set; }

    public string Message { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    public string? Response { get; set; }
    public DateTime? RespondedAt { get; set; }
}