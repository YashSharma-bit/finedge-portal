using System.ComponentModel.DataAnnotations;
using FinEdge.Api.Domain;

namespace FinEdge.Api.Application;

public record CreateLoanRequest(
    [Required, MinLength(2), MaxLength(120)] string ApplicantName,
    [Required, EmailAddress] string ApplicantEmail,
    [Required] string LoanType,
    [Range(1000, 10000000)] decimal PrincipalAmount,
    [Range(3, 360)] int TenureMonths,
    [Range(300, 900)] int CreditScore
);

public record UpdateLoanStatusRequest(
    [Required] LoanStatus Status,
    [MaxLength(500)] string? ReviewerNotes
);

public record LoanResponse(
    Guid Id,
    string ApplicantName,
    string ApplicantEmail,
    string LoanType,
    decimal PrincipalAmount,
    int TenureMonths,
    decimal AnnualInterestRate,
    decimal MonthlyEmi,
    int CreditScore,
    string Status,
    string? ReviewerNotes,
    DateTime CreatedAtUtc
);

public record PortfolioSummaryResponse(
    int TotalApplications,
    int ApprovedCount,
    int PendingCount,
    decimal TotalApprovedVolume,
    decimal AverageInterestRate
);

public record LoginRequest(
    [Required] string Username,
    [Required] string Role
);

public record AuthResponse(
    string Token,
    string Username,
    string Role,
    DateTime ExpiresAtUtc
);
