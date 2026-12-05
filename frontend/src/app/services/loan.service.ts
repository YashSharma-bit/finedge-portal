import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateLoanPayload, LoanApplication, PortfolioSummary } from '../models/loan.model';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class LoanService {
  private readonly apiBase = 'http://localhost:5000/api/loans';

  constructor(
    private readonly http: HttpClient,
    private readonly auth: AuthService
  ) {}

  getLoans(): Observable<LoanApplication[]> {
    return this.http.get<LoanApplication[]>(this.apiBase);
  }

  getSummary(): Observable<PortfolioSummary> {
    return this.http.get<PortfolioSummary>(`${this.apiBase}/summary`);
  }

  submitLoan(payload: CreateLoanPayload): Observable<LoanApplication> {
    return this.http.post<LoanApplication>(this.apiBase, payload);
  }

  updateStatus(id: string, status: number, reviewerNotes: string): Observable<LoanApplication> {
    const headers = this.auth.token
      ? new HttpHeaders({ Authorization: `Bearer ${this.auth.token}` })
      : new HttpHeaders();

    return this.http.patch<LoanApplication>(
      `${this.apiBase}/${id}/status`,
      { status, reviewerNotes },
      { headers }
    );
  }
}
