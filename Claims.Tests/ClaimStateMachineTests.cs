using Claims.Api.Domain;

namespace Claims.Tests;

public class ClaimStateMachineTests
{
    [Theory]
    [InlineData(ClaimStatus.Submitted, ClaimStatus.Assigned)]
    [InlineData(ClaimStatus.Assigned, ClaimStatus.UnderReview)]
    [InlineData(ClaimStatus.UnderReview, ClaimStatus.InfoRequested)]
    [InlineData(ClaimStatus.InfoRequested, ClaimStatus.UnderReview)]
    [InlineData(ClaimStatus.UnderReview, ClaimStatus.Approved)]
    [InlineData(ClaimStatus.UnderReview, ClaimStatus.Rejected)]
    public void Allows_valid_transitions(ClaimStatus from, ClaimStatus to) =>
        Assert.True(ClaimStateMachine.CanTransition(from, to));

    [Theory]
    [InlineData(ClaimStatus.Submitted, ClaimStatus.Approved)]      // skip review
    [InlineData(ClaimStatus.Assigned, ClaimStatus.Approved)]       // skip review
    [InlineData(ClaimStatus.InfoRequested, ClaimStatus.Approved)]  // decide while waiting on claimant
    [InlineData(ClaimStatus.Approved, ClaimStatus.Rejected)]       // final state
    [InlineData(ClaimStatus.Rejected, ClaimStatus.UnderReview)]    // final state
    public void Blocks_invalid_transitions(ClaimStatus from, ClaimStatus to) =>
        Assert.False(ClaimStateMachine.CanTransition(from, to));

    [Fact]
    public void New_claim_starts_as_submitted() =>
        Assert.Equal(ClaimStatus.Submitted, new Claim().Status);

    [Fact]
    public void Invalid_transition_throws_and_keeps_status()
    {
        var claim = new Claim();
        Assert.Throws<InvalidOperationException>(() => claim.TransitionTo(ClaimStatus.Approved));
        Assert.Equal(ClaimStatus.Submitted, claim.Status);
    }
}