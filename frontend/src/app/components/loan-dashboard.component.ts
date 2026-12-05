import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LoanApplication, PortfolioSummary } from '../models/loan.model';
import { AuthService } from '../services/auth.service';
import { LoanService } from '../services/loan.service';

@Component({
  selector: 'app-loan-dashboard',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="page">
      <header class="topbar">
        <div>
          <h1>FinEdge Portal</h1>
          <p class="subtitle">Enterprise Banking &amp; Loan Servicing (ASP.NET Core + EF Core + Angular)</p>
        </div>
        <div class="role-box">
          <span>Active Role: <strong>{{ auth.role }}</strong></span>
          <button type="button" (click)="switchToUnderwriter()">Sign In as Underwriter (JWT)</button>
        </div>
      </header>

      <section class="summary-grid" *ngIf="summary">
        <div class="card">
          <span class="label">Total Applications</span>
          <strong>{{ summary.totalApplications }}</strong>
        </div>
        <div class="card">
          <span class="label">Approved</span>
          <strong>{{ summary.approvedCount }}</strong>
        </div>
        <div class="card">
          <span class="label">Pending Review</span>
          <strong>{{ summary.pendingCount }}</strong>
        </div>
        <div class="card">
          <span class="label">Avg Interest Rate</span>
          <strong>{{ summary.averageInterestRate }}%</strong>
        </div>
      </section>

      <div class="content-grid">
        <section class="panel">
          <h2>New Loan Application</h2>
          <form [formGroup]="loanForm" (ngSubmit)="onSubmit()">
            <label>
              Applicant Name
              <input formControlName="applicantName" placeholder="e.g. Ananya Rao" />
            </label>
            <label>
              Applicant Email
              <input formControlName="applicantEmail" type="email" placeholder="ananya@example.com" />
            </label>
            <label>
              Loan Type
              <select formControlName="loanType">
                <option value="Home">Home</option>
                <option value="Auto">Auto</option>
                <option value="Personal">Personal</option>
              </select>
            </label>
            <label>
              Principal Amount (INR)
              <input formControlName="principalAmount" type="number" />
            </label>
            <label>
              Tenure (Months)
              <input formControlName="tenureMonths" type="number" />
            </label>
            <label>
              Credit Score
              <input formControlName="creditScore" type="number" />
            </label>
            <button type="submit" [disabled]="loanForm.invalid || submitting">
              {{ submitting ? 'Submitting...' : 'Submit Application' }}
            </button>
            <p class="error" *ngIf="errorMessage">{{ errorMessage }}</p>
          </form>
        </section>

        <section class="panel">
          <h2>Loan Origination Queue</h2>
          <table>
            <thead>
              <tr>
                <th>Applicant</th>
                <th>Type</th>
                <th>Principal</th>
                <th>EMI</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let loan of loans">
                <td>{{ loan.applicantName }}</td>
                <td>{{ loan.loanType }}</td>
                <td>{{ loan.principalAmount | number }}</td>
                <td>{{ loan.monthlyEmi | number:'1.2-2' }}</td>
                <td>{{ loan.status }}</td>
                <td>
                  <button
                    type="button"
                    *ngIf="auth.isUnderwriterOrAdmin() && loan.status !== 'Approved'"
                    (click)="approveLoan(loan.id)">
                    Approve
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </section>
      </div>
    </div>
  `,
  styles: [`
    .page { max-width: 1120px; margin: 0 auto; padding: 24px; }
    .topbar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; gap: 12px; flex-wrap: wrap; }
    .subtitle { color: #475569; font-size: 0.9rem; }
    .role-box { display: flex; align-items: center; gap: 10px; }
    .summary-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 12px; margin-bottom: 20px; }
    .card, .panel { background: #ffffff; border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px; }
    .label { display: block; font-size: 0.8rem; color: #64748b; }
    .card strong { font-size: 1.4rem; }
    .content-grid { display: grid; grid-template-columns: 320px 1fr; gap: 16px; }
    @media (max-width: 860px) { .content-grid { grid-template-columns: 1fr; } }
    form { display: flex; flex-direction: column; gap: 10px; margin-top: 10px; }
    label { display: flex; flex-direction: column; font-size: 0.85rem; gap: 4px; }
    input, select { padding: 8px; border: 1px solid #cbd5e1; border-radius: 6px; }
    button { background: #1d4ed8; color: #ffffff; border: none; padding: 8px 12px; border-radius: 6px; cursor: pointer; }
    button:disabled { opacity: 0.6; cursor: not-allowed; }
    table { width: 100%; border-collapse: collapse; margin-top: 10px; font-size: 0.9rem; }
    th, td { text-align: left; padding: 8px; border-bottom: 1px solid #e2e8f0; }
    .error { color: #dc2626; font-size: 0.85rem; }
  `]
})
export class LoanDashboardComponent implements OnInit {
  loans: LoanApplication[] = [];
  summary: PortfolioSummary | null = null;
  submitting = false;
  errorMessage = '';

  loanForm = this.fb.nonNullable.group({
    applicantName: ['', [Validators.required, Validators.minLength(2)]],
    applicantEmail: ['', [Validators.required, Validators.email]],
    loanType: ['Personal', Validators.required],
    principalAmount: [250000, [Validators.required, Validators.min(1000)]],
    tenureMonths: [24, [Validators.required, Validators.min(3)]],
    creditScore: [750, [Validators.required, Validators.min(300), Validators.max(900)]]
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly loanService: LoanService,
    public readonly auth: AuthService
  ) {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loanService.getLoans().subscribe({
      next: (data) => (this.loans = data),
      error: () => (this.errorMessage = 'Unable to reach FinEdge.Api on localhost:5000')
    });
    this.loanService.getSummary().subscribe({
      next: (data) => (this.summary = data)
    });
  }

  switchToUnderwriter(): void {
    this.auth.login('underwriter.yash', 'Underwriter').subscribe({
      next: () => this.loadDashboard(),
      error: () => (this.errorMessage = 'JWT login failed; verify API is running.')
    });
  }

  onSubmit(): void {
    if (this.loanForm.invalid) return;
    this.submitting = true;
    this.errorMessage = '';

    this.loanService.submitLoan(this.loanForm.getRawValue()).subscribe({
      next: () => {
        this.submitting = false;
        this.loanForm.patchValue({ applicantName: '', applicantEmail: '' });
        this.loadDashboard();
      },
      error: () => {
        this.submitting = false;
        this.errorMessage = 'Failed to submit loan application.';
      }
    });
  }

  approveLoan(id: string): void {
    this.loanService.updateStatus(id, 2, 'Approved via Angular Underwriter Portal').subscribe({
      next: () => this.loadDashboard(),
      error: () => (this.errorMessage = 'Approval failed; verify Underwriter JWT role.')
    });
  }
}
