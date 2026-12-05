using FinEdge.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace FinEdge.Api.Infrastructure;

public class FinEdgeDbContext : DbContext
{
    public FinEdgeDbContext(DbContextOptions<FinEdgeDbContext> options) : base(options) { }

    public DbSet<LoanApplication> LoanApplications => Set<LoanApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<LoanApplication>();
        entity.HasKey(x => x.Id);
        entity.Property(x => x.ApplicantName).HasMaxLength(120).IsRequired();
        entity.Property(x => x.ApplicantEmail).HasMaxLength(180).IsRequired();
        entity.Property(x => x.LoanType).HasMaxLength(40).IsRequired();
        entity.Property(x => x.PrincipalAmount).HasPrecision(18, 2);
        entity.Property(x => x.AnnualInterestRate).HasPrecision(5, 2);
        entity.Property(x => x.MonthlyEmi).HasPrecision(18, 2);
        entity.Property(x => x.ReviewerNotes).HasMaxLength(500);

        entity.HasIndex(x => new { x.Status, x.CreatedAtUtc });
        entity.HasIndex(x => x.ApplicantEmail);
    }
}
