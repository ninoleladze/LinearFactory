import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-verify-email',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="auth-container">
      <nz-card class="auth-card" [nzBordered]="false">
        <div class="auth-logo">
          <div class="logo-icon">
            <span nz-icon nzType="mail" nzTheme="outline"></span>
          </div>
          <h1>Verify Your Email</h1>
          <p>Enter the 6-digit code sent to <strong>{{ email }}</strong></p>
        </div>
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <nz-form-item>
            <nz-form-label nzRequired>Verification Code</nz-form-label>
            <nz-form-control nzErrorTip="Please enter the 6-digit code">
              <nz-input-group nzPrefixIcon="number">
                <input nz-input formControlName="code" maxlength="6" placeholder="000000"
                  style="letter-spacing:8px;font-size:20px;font-weight:700;text-align:center;">
              </nz-input-group>
            </nz-form-control>
          </nz-form-item>
          <button nz-button nzType="primary" nzBlock [nzLoading]="loading()" type="submit">
            {{ loading() ? 'Verifying...' : 'Verify Email' }}
          </button>
          <button nz-button nzBlock type="button" style="margin-top:12px;" (click)="resendCode()">
            Resend Code
          </button>
          <div class="auth-footer">
            <a routerLink="/auth/login">Back to Sign In</a>
          </div>
        </form>
      </nz-card>
    </div>
  `,
  styles: [`
    .auth-container { display:flex; justify-content:center; align-items:center; min-height:100vh; background:#0a0e17; padding:24px; }
    .auth-card { width:400px; background:#1a2332; border:1px solid rgba(255,255,255,0.08); border-radius:16px; }
    .auth-logo { text-align:center; margin-bottom:32px; }
    .logo-icon { width:56px; height:56px; background:linear-gradient(135deg,#1890ff,#096dd9); border-radius:12px; display:flex; align-items:center; justify-content:center; margin:0 auto 16px; font-size:28px; color:#fff; }
    .auth-logo h1 { color:#e5e7eb; font-size:22px; font-weight:700; margin:0 0 8px; }
    .auth-logo p { color:#9ca3af; margin:0; font-size:13px; }
    .auth-logo p strong { color:#e5e7eb; }
    .auth-footer { text-align:center; margin-top:20px; }
    .auth-footer a { color:#1890ff; font-size:13px; }
  `]
})
export class VerifyEmailComponent implements OnInit {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private message = inject(NzMessageService);

  form = this.fb.group({
    code: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]]
  });
  email = '';
  loading = signal(false);

  ngOnInit(): void {
    this.email = this.route.snapshot.queryParamMap.get('email') || '';
  }

  onSubmit(): void {
    if (this.form.invalid || !this.email) return;
    this.loading.set(true);
    this.authService.verifyEmail({ email: this.email, code: this.form.value.code! }).subscribe({
      next: () => {
        this.message.success('Email verified! You can now log in.');
        this.router.navigate(['/auth/login']);
      },
      error: (err: { message?: string }) => {
        this.message.error(err.message || 'Verification failed');
        this.loading.set(false);
      }
    });
  }

  resendCode(): void {
    if (!this.email) return;
    this.authService.resendCode({ email: this.email }).subscribe({
      next: () => this.message.success('A new code has been sent.'),
      error: () => this.message.error('Could not resend code.')
    });
  }
}
