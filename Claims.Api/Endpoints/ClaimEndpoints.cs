using Claims.Api.Data;
using Claims.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Claims.Api.Messaging;

namespace Claims.Api.Endpoints;

public record SubmitClaimRequest(string ClaimantName, string ClaimantEmail,
    string Description, DateTime IncidentDate, decimal AmountClaimed);
public record AssignRequest(string Officer);
public record RequestInfoRequest(string Message);
public record RespondInfoRequest(string Response);
public record DecideRequest(bool Approved, decimal? ApprovedAmount,
    string Reason, string DecidedBy);

public static class ClaimEndpoints
{
    public static void MapClaimEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/claims");

        // Claimant: submit a claim
        g.MapPost("/", async (SubmitClaimRequest r, ClaimsDbContext db, ClaimEventPublisher pub) =>
        {
            if (r.AmountClaimed <= 0) return Results.BadRequest("Amount must be positive.");
            if (r.IncidentDate.Date > DateTime.UtcNow.Date) return Results.BadRequest("Incident date is in the future.");
            var c = new Claim
            {
                ClaimNumber = $"CLM-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(10000, 99999)}",
                ClaimantName = r.ClaimantName,
                ClaimantEmail = r.ClaimantEmail,
                Description = r.Description,
                IncidentDate = DateTime.SpecifyKind(r.IncidentDate, DateTimeKind.Utc),
                AmountClaimed = r.AmountClaimed
            };
            db.Claims.Add(c);
            await db.SaveChangesAsync();
            await pub.PublishAsync(new ClaimStatusChanged(c.Id, c.ClaimNumber, c.Status.ToString(), DateTime.UtcNow));
            return Results.Created($"/api/claims/{c.Id}", c);
        })
        .RequireRole("claimant");

        // Anyone: view one claim with its history (no role check)
        g.MapGet("/{id:guid}", async (Guid id, ClaimsDbContext db) =>
            await db.Claims.Include(c => c.InfoRequests).Include(c => c.Decision)
                .FirstOrDefaultAsync(c => c.Id == id) is { } c ? Results.Ok(c) : Results.NotFound());

        // Staff: list claims, e.g. ?status=Submitted for the unassigned queue
        g.MapGet("/", async (ClaimStatus? status, ClaimsDbContext db) =>
            Results.Ok(await db.Claims.Where(c => status == null || c.Status == status)
                .OrderBy(c => c.CreatedAt).ToListAsync()))
        .RequireRole("staff");

        // Staff: pick up a claim
        g.MapPost("/{id:guid}/assign", (Guid id, AssignRequest r, ClaimsDbContext db, ClaimEventPublisher pub) =>
            Transition(id, db, pub, c => { c.TransitionTo(ClaimStatus.Assigned); c.AssignedOfficer = r.Officer; }))
        .RequireRole("staff");

        // Staff: start the review
        g.MapPost("/{id:guid}/start-review", (Guid id, ClaimsDbContext db, ClaimEventPublisher pub ) =>
            Transition(id, db, pub, c => c.TransitionTo(ClaimStatus.UnderReview)))
        .RequireRole("staff");

        // Staff: ask the claimant for more information
        g.MapPost("/{id:guid}/request-info", (Guid id, RequestInfoRequest r, ClaimsDbContext db, ClaimEventPublisher pub) =>
            Transition(id, db, pub, c =>
            {
                c.TransitionTo(ClaimStatus.InfoRequested);
                db.InfoRequests.Add(new InfoRequest { ClaimId = c.Id, Message = r.Message });
            }))
        .RequireRole("staff");

        // Claimant: answer the open info request
        g.MapPost("/{id:guid}/respond-info", (Guid id, RespondInfoRequest r, ClaimsDbContext db, ClaimEventPublisher pub) =>
            Transition(id, db, pub, c =>
            {
                var open = c.InfoRequests.FirstOrDefault(i => i.Response == null)
                    ?? throw new InvalidOperationException("No open info request.");
                c.TransitionTo(ClaimStatus.UnderReview);
                open.Response = r.Response;
                open.RespondedAt = DateTime.UtcNow;
            }))
        .RequireRole("claimant");

        // Staff: approve or reject
        g.MapPost("/{id:guid}/decide", (Guid id, DecideRequest r, ClaimsDbContext db, ClaimEventPublisher pub) =>
            Transition(id, db, pub, c =>
            {
                if (r.Approved && (r.ApprovedAmount is null or <= 0 || r.ApprovedAmount > c.AmountClaimed))
                    throw new InvalidOperationException("Approved amount must be between 0 and the claimed amount.");
                c.TransitionTo(r.Approved ? ClaimStatus.Approved : ClaimStatus.Rejected);
                db.Decisions.Add(new Decision
                {
                    ClaimId = c.Id,
                    Approved = r.Approved,
                    ApprovedAmount = r.Approved ? r.ApprovedAmount : null,
                    Reason = r.Reason,
                    DecidedBy = r.DecidedBy
                });
            }))
        .RequireRole("staff");
    }

    // Shared helper: load, apply the change, save; a broken rule returns 409 Conflict
    private static async Task<IResult> Transition(Guid id, ClaimsDbContext db, ClaimEventPublisher pub, Action<Claim> change)
    {
        var c = await db.Claims.Include(x => x.InfoRequests).FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return Results.NotFound();
        try { change(c); }
        catch (InvalidOperationException ex) { return Results.Conflict(new { error = ex.Message }); }
        await db.SaveChangesAsync();
        await pub.PublishAsync(new ClaimStatusChanged(c.Id, c.ClaimNumber, c.Status.ToString(), DateTime.UtcNow));
        return Results.Ok(new { c.Id, c.ClaimNumber, Status = c.Status.ToString(), c.AssignedOfficer });
    }
}