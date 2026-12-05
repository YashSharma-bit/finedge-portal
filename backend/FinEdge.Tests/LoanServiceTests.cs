using FinEdge.Api.Application;
using FinEdge.Api.Domain;
using FinEdge.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FinEdge.Tests;

public class LoanServiceTests
{
    private static FinEdgeDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<FinEdgeDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new FinEdgeDbContext(options);
    }

    [Fact]
    public void DetermineInterestRate_AppliesDiscountForHighCreditScore()
    {
        var pricing = new LoanPricingService();

        var rate = pricing.DetermineInterestRate(creditScore: 800, loanType: "Home");

        Assert.Equal(7.50m, rate);
    }

    [Fact]
    public void CalculateMonthlyEmi_ReturnsPositiveRoundedInstallment()
    {
        var pricing = new LoanPricingService();

        var emi = pricing.CalculateMonthlyEmi(principal: 100000m, annualRatePercent: 12m, tenureMonths: 12);

        Assert.Equal(8884.88m, emi);
    }

    [Fact]
    public async Task SubmitLoanAndUpdateStatus_PersistsAndComputesPortfolioSummary()
    {
        await using var db = CreateInMemoryDb(nameof(SubmitLoanAndUpdateStatus_PersistsAndComputesPortfolioSummary));
        var repo = new LoanRepository(db);
        var uow = new UnitOfWork(db);
        var pricing = new LoanPricingService();
        var service = new LoanApplicationService(repo, uow, pricing);

        var created = await service.SubmitLoanAsync(new CreateLoanRequest(
            ApplicantName: "Rohan Verma",
            ApplicantEmail: "rohan@example.com",
            LoanType: "Personal",
            PrincipalAmount: 500000m,
            TenureMonths: 24,
            CreditScore: 760
        ));

        Assert.Equal("Submitted", created.Status);
        Assert.Equal(11.50m, created.AnnualInterestRate);
        Assert.True(created.MonthlyEmi > 20000m);

        var updated = await service.UpdateStatusAsync(created.Id, new UpdateLoanStatusRequest(
            Status: LoanStatus.Approved,
            ReviewerNotes: "Credit and income checks passed."
        ));

        Assert.NotNull(updated);
        Assert.Equal("Approved", updated!.Status);

        var summary = await service.GetPortfolioSummaryAsync();
        Assert.Equal(1, summary.TotalApplications);
        Assert.Equal(1, summary.ApprovedCount);
        Assert.Equal(500000m, summary.TotalApprovedVolume);
    }

    [Fact]
    public async Task SubmitLoan_LowCreditScoreRoutesToUnderReview()
    {
        await using var db = CreateInMemoryDb(nameof(SubmitLoan_LowCreditScoreRoutesToUnderReview));
        var service = new LoanApplicationService(new LoanRepository(db), new UnitOfWork(db), new LoanPricingService());

        var created = await service.SubmitLoanAsync(new CreateLoanRequest(
            ApplicantName: "Neha Kapoor",
            ApplicantEmail: "neha@example.com",
            LoanType: "Auto",
            PrincipalAmount: 300000m,
            TenureMonths: 36,
            CreditScore: 610
        ));

        Assert.Equal("UnderReview", created.Status);
        Assert.Equal(12.35m, created.AnnualInterestRate);
    }
}
