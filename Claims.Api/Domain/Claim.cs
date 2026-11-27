namespace Claims.Api.Domain;

public class Claim
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ClaimNumber { get; set; } = string.Empty;

    public string ClaimantName { get; set; } = string.Empty;
    public string ClaimantEmail { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public DateTime IncidentDate { get; set; }
    public decimal AmountClaimed { get; set; }

    public ClaimStatus Status { get; private set; } = ClaimStatus.Submitted;
    public string? AssignedOfficer { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<InfoRequest> InfoRequests { get; set; } = new();
    public Decision? Decision { get; set; }

    public void TransitionTo(ClaimStatus next)
    {
        if (!ClaimStateMachine.CanTransition(Status, next))
            throw new InvalidOperationException(
                $"Cannot move claim from {Status} to {next}.");

        Status = next;
        UpdatedAt = DateTime.UtcNow;
    }
}