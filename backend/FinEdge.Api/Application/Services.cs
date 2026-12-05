using FinEdge.Api.Domain;

namespace FinEdge.Api.Application;

public class LoanPricingService : ILoanPricingService
{
    public decimal DetermineInterestRate(int creditScore, string loanType)
    {
        decimal baseRate = loanType.Trim().ToLowerInvariant() switch
        {
            "home" => 8.25m,
            "auto" => 9.10m,
            _ => 11.50m
        };

        decimal riskAdjustment = creditScore switch
        {
            >= 780 => -0.75m,
            >= 720 => 0.00m,
            >= 660 => 1.50m,
            _ => 3.25m
        };

        return Math.Round(baseRate + riskAdjustment, 2);
    }

    public decimal CalculateMonthlyEmi(decimal principal, decimal annualRatePercent, int tenureMonths)
    {
        if (principal <= 0) throw new ArgumentOutOfRangeException(nameof(principal));
        if (tenureMonths <= 0) throw new ArgumentOutOfRangeException(nameof(tenureMonths));

        if (annualRatePercent <= 0)
        {
            return Math.Round(principal / tenureMonths, 2);
        }

        double monthlyRate = (double)(annualRatePercent / 12m / 100m);
        double factor = Math.Pow(1 + monthlyRate, tenureMonths);
        double emi = (double)principal * monthlyRate * factor / (factor - 1);
        return Math.Round((decimal)emi, 2);
    }
}

public class LoanApplicationService : ILoanApplicationService
{
    private readonly ILoanRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoanPricingService _pricingService;

    public LoanApplicationService(
        ILoanRepository repository,
        IUnitOfWork unitOfWork,
        ILoanPricingService pricingService)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _pricingService = pricingService;
    }

    public async Task<IReadOnlyList<LoanResponse>> ListLoansAsync(LoanStatus? status = null, CancellationToken ct = default)
    {
        var loans = await _repository.GetAllAsync(status, ct);
        return loans.Select(MapToResponse).ToList();
    }

    public async Task<LoanResponse?> GetLoanAsync(Guid id, CancellationToken ct = default)
    {
        var loan = await _repository.GetByIdAsync(id, ct);
        return loan is null ? null : MapToResponse(loan);
    }

    public async Task<LoanResponse> SubmitLoanAsync(CreateLoanRequest request, CancellationToken ct = default)
    {
        var rate = _pricingService.DetermineInterestRate(request.CreditScore, request.LoanType);
        var emi = _pricingService.CalculateMonthlyEmi(request.PrincipalAmount, rate, request.TenureMonths);

        var entity = new LoanApplication
        {
            ApplicantName = request.ApplicantName.Trim(),
            ApplicantEmail = request.ApplicantEmail.Trim().ToLowerInvariant(),
            LoanType = request.LoanType.Trim(),
            PrincipalAmount = request.PrincipalAmount,
            TenureMonths = request.TenureMonths,
            AnnualInterestRate = rate,
            MonthlyEmi = emi,
            CreditScore = request.CreditScore,
            Status = request.CreditScore >= 650 ? LoanStatus.Submitted : LoanStatus.UnderReview
        };

        await _repository.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapToResponse(entity);
    }

    public async Task<LoanResponse?> UpdateStatusAsync(Guid id, UpdateLoanStatusRequest request, CancellationToken ct = default)
    {
        var loan = await _repository.GetByIdAsync(id, ct);
        if (loan is null) return null;

        loan.Status = request.Status;
        loan.ReviewerNotes = request.ReviewerNotes?.Trim();
        loan.UpdatedAtUtc = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);
        return MapToResponse(loan);
    }

    public async Task<PortfolioSummaryResponse> GetPortfolioSummaryAsync(CancellationToken ct = default)
    {
        var loans = await _repository.GetAllAsync(null, ct);
        var approved = loans.Where(l => l.Status is LoanStatus.Approved or LoanStatus.Disbursed).ToList();
        var pendingCount = loans.Count(l => l.Status is LoanStatus.Submitted or LoanStatus.UnderReview);

        return new PortfolioSummaryResponse(
            TotalApplications: loans.Count,
            ApprovedCount: approved.Count,
            PendingCount: pendingCount,
            TotalApprovedVolume: approved.Sum(l => l.PrincipalAmount),
            AverageInterestRate: loans.Count == 0 ? 0m : Math.Round(loans.Average(l => l.AnnualInterestRate), 2)
        );
    }

    private static LoanResponse MapToResponse(LoanApplication loan) => new(
        loan.Id,
        loan.ApplicantName,
        loan.ApplicantEmail,
        loan.LoanType,
        loan.PrincipalAmount,
        loan.TenureMonths,
        loan.AnnualInterestRate,
        loan.MonthlyEmi,
        loan.CreditScore,
        loan.Status.ToString(),
        loan.ReviewerNotes,
        loan.CreatedAtUtc
    );
}
