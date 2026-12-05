export interface LoanApplication {
  id: string;
  applicantName: string;
  applicantEmail: string;
  loanType: string;
  principalAmount: number;
  tenureMonths: number;
  annualInterestRate: number;
  monthlyEmi: number;
  creditScore: number;
  status: string;
  reviewerNotes?: string | null;
  createdAtUtc: string;
}

export interface CreateLoanPayload {
  applicantName: string;
  applicantEmail: string;
  loanType: string;
  principalAmount: number;
  tenureMonths: number;
  creditScore: number;
}

export interface PortfolioSummary {
  totalApplications: number;
  approvedCount: number;
  pendingCount: number;
  totalApprovedVolume: number;
  averageInterestRate: number;
}

export interface AuthResponse {
  token: string;
  username: string;
  role: string;
  expiresAtUtc: string;
}
