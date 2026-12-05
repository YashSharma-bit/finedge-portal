namespace FinEdge.Api.Domain;

public enum LoanStatus
{
    Submitted = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3,
    Disbursed = 4
}

public class LoanApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ApplicantName { get; set; } = string.Empty;
    public string ApplicantEmail { get; set; } = string.Empty;
    public string LoanType { get; set; } = "Personal";
    public decimal PrincipalAmount { get; set; }
    public int TenureMonths { get; set; }
    public decimal AnnualInterestRate { get; set; }
    public decimal MonthlyEmi { get; set; }
    public int CreditScore { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Submitted;
    public string? ReviewerNotes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
