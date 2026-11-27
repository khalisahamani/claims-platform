using Claims.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Data;

public class ClaimsDbContext : DbContext
{
    public ClaimsDbContext(DbContextOptions<ClaimsDbContext> options) : base(options) { }

    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<InfoRequest> InfoRequests => Set<InfoRequest>();
    public DbSet<Decision> Decisions => Set<Decision>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Claim>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasIndex(c => c.ClaimNumber).IsUnique();
            e.Property(c => c.ClaimNumber).HasMaxLength(30).IsRequired();
            e.Property(c => c.ClaimantName).HasMaxLength(200).IsRequired();
            e.Property(c => c.ClaimantEmail).HasMaxLength(200).IsRequired();
            e.Property(c => c.Description).HasMaxLength(2000).IsRequired();
            e.Property(c => c.AmountClaimed).HasPrecision(18, 2);
            e.Property(c => c.Status).HasConversion<string>().HasMaxLength(30);

            e.HasMany(c => c.InfoRequests)
             .WithOne()
             .HasForeignKey(i => i.ClaimId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(c => c.Decision)
             .WithOne()
             .HasForeignKey<Decision>(d => d.ClaimId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Decision>(e =>
        {
            e.Property(d => d.ApprovedAmount).HasPrecision(18, 2);
            e.Property(d => d.Reason).HasMaxLength(2000);
        });
    }
}