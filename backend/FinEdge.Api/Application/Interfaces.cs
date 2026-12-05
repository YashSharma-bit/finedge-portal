using FinEdge.Api.Domain;

namespace FinEdge.Api.Application;

public interface ILoanRepository
{
    Task<IReadOnlyList<LoanApplication>> GetAllAsync(LoanStatus? status = null, CancellationToken ct = default);
    Task<LoanApplication?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(LoanApplication loan, CancellationToken ct = default);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface ILoanPricingService
{
    decimal DetermineInterestRate(int creditScore, string loanType);
    decimal CalculateMonthlyEmi(decimal principal, decimal annualRatePercent, int tenureMonths);
}

public interface ILoanApplicationService
{
    Task<IReadOnlyList<LoanResponse>> ListLoansAsync(LoanStatus? status = null, CancellationToken ct = default);
    Task<LoanResponse?> GetLoanAsync(Guid id, CancellationToken ct = default);
    Task<LoanResponse> SubmitLoanAsync(CreateLoanRequest request, CancellationToken ct = default);
    Task<LoanResponse?> UpdateStatusAsync(Guid id, UpdateLoanStatusRequest request, CancellationToken ct = default);
    Task<PortfolioSummaryResponse> GetPortfolioSummaryAsync(CancellationToken ct = default);
}
