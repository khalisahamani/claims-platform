using Claims.Api.Data;
using Claims.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Endpoints;

public static class DashboardEndpoints
{
    // Claims that are still open = money we may still have to pay
    private static readonly ClaimStatus[] Open =
        [ClaimStatus.Submitted, ClaimStatus.Assigned, ClaimStatus.UnderReview, ClaimStatus.InfoRequested];

    public static void MapDashboardEndpoints(this WebApplication app)
    {
        app.MapGet("/api/dashboard", async (ClaimsDbContext db) =>
        {
            var byStatus = await db.Claims
                .GroupBy(c => c.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var byOfficer = await db.Claims
                .Where(c => c.AssignedOfficer != null && Open.Contains(c.Status))
                .GroupBy(c => c.AssignedOfficer)
                .Select(g => new { Officer = g.Key, OpenClaims = g.Count(), Exposure = g.Sum(c => c.AmountClaimed) })
                .ToListAsync();

            var unassigned = await db.Claims.CountAsync(c => c.Status == ClaimStatus.Submitted);
            var openExposure = await db.Claims.Where(c => Open.Contains(c.Status))
                .SumAsync(c => (decimal?)c.AmountClaimed) ?? 0m;
            var approvedLiability = await db.Decisions.Where(d => d.Approved)
                .SumAsync(d => d.ApprovedAmount) ?? 0m;

            return Results.Ok(new { unassigned, openExposure, approvedLiability, byStatus, byOfficer });
        }).RequireRole("staff");
    }
}