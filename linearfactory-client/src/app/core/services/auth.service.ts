import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import {
  AuthResponse, LoginDto, RegisterDto, VerifyCodeDto, ResendCodeDto,
  ForgotPasswordDto, ResetPasswordDto, ChangePasswordDto, RefreshTokenDto
} from '../models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = `${environment.apiUrl}/auth`;
  private currentUserSubject = new BehaviorSubject<AuthResponse | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient, private router: Router) {
    const stored = localStorage.getItem('auth');
    if (stored) this.currentUserSubject.next(JSON.parse(stored));
  }

  register(dto: RegisterDto): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/register`, dto);
  }

  verifyEmail(dto: VerifyCodeDto): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/verify-email`, dto);
  }

  resendCode(dto: ResendCodeDto): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/resend-code`, dto);
  }

  login(dto: LoginDto): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, dto).pipe(
      tap(response => {
        localStorage.setItem('auth', JSON.stringify(response));
        this.currentUserSubject.next(response);
      })
    );
  }

  forgotPassword(dto: ForgotPasswordDto): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/forgot-password`, dto);
  }

  verifyResetCode(dto: VerifyCodeDto): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/verify-reset-code`, dto);
  }

  resetPassword(dto: ResetPasswordDto): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/reset-password`, dto);
  }

  changePassword(dto: ChangePasswordDto): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/change-password`, dto);
  }

  refreshToken(): Observable<AuthResponse> {
    const auth = this.currentUserSubject.value;
    const dto: RefreshTokenDto = {
      accessToken: auth?.accessToken ?? '',
      refreshToken: auth?.refreshToken ?? ''
    };
    return this.http.post<AuthResponse>(`${this.apiUrl}/refresh-token`, dto).pipe(
      tap(response => {
        localStorage.setItem('auth', JSON.stringify(response));
        this.currentUserSubject.next(response);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('auth');
    this.currentUserSubject.next(null);
    this.router.navigate(['/auth/login']);
  }

  getAccessToken(): string | null { return this.currentUserSubject.value?.accessToken ?? null; }
  getRefreshToken(): string | null { return this.currentUserSubject.value?.refreshToken ?? null; }
  isLoggedIn(): boolean { return !!this.currentUserSubject.value; }
  hasRole(role: string): boolean { return this.currentUserSubject.value?.roles?.includes(role) ?? false; }
  hasAnyRole(roles: string[]): boolean { return roles.some(r => this.hasRole(r)); }
  getCurrentUser(): AuthResponse | null { return this.currentUserSubject.value; }
}
