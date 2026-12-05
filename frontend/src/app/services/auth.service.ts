import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { AuthResponse } from '../models/loan.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiBase = 'http://localhost:5000/api/auth';
  private tokenValue: string | null = null;
  private roleValue = 'Customer';

  constructor(private readonly http: HttpClient) {}

  login(username: string, role: string): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.apiBase}/token`, { username, role })
      .pipe(
        tap((res) => {
          this.tokenValue = res.token;
          this.roleValue = res.role;
        })
      );
  }

  get token(): string | null {
    return this.tokenValue;
  }

  get role(): string {
    return this.roleValue;
  }

  isUnderwriterOrAdmin(): boolean {
    return this.roleValue === 'Underwriter' || this.roleValue === 'Admin';
  }
}
