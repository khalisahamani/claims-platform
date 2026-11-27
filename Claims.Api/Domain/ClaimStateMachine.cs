namespace Claims.Api.Domain;

public static class ClaimStateMachine
{
    private static readonly Dictionary<ClaimStatus, ClaimStatus[]> Allowed = new()
    {
        [ClaimStatus.Submitted] = [ClaimStatus.Assigned],
        [ClaimStatus.Assigned] = [ClaimStatus.UnderReview],
        [ClaimStatus.UnderReview] = [ClaimStatus.InfoRequested, ClaimStatus.Approved, ClaimStatus.Rejected],
        [ClaimStatus.InfoRequested] = [ClaimStatus.UnderReview],
        [ClaimStatus.Approved] = [],
        [ClaimStatus.Rejected] = [],
    };

    public static bool CanTransition(ClaimStatus from, ClaimStatus to) =>
        Allowed[from].Contains(to);
}