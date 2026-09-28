import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-forgot-password',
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
            <span nz-icon nzType="key" nzTheme="outline"></span>
          </div>
          <h1>Forgot Password</h1>
          <p>Enter your email to receive a reset code</p>
        </div>
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <nz-form-item>
            <nz-form-label nzRequired>Email</nz-form-label>
            <nz-form-control nzErrorTip="Please enter a valid email">
              <nz-input-group nzPrefixIcon="mail">
                <input nz-input formControlName="email" type="email" placeholder="you@company.com">
              </nz-input-group>
            </nz-form-control>
          </nz-form-item>
          <button nz-button nzType="primary" nzBlock [nzLoading]="loading()" type="submit">
            {{ loading() ? 'Sending...' : 'Send Reset Code' }}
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
    .auth-card { width:420px; background:#1a2332; border:1px solid rgba(255,255,255,0.08); border-radius:16px; }
    .auth-logo { text-align:center; margin-bottom:32px; }
    .logo-icon { width:56px; height:56px; background:linear-gradient(135deg,#1890ff,#096dd9); border-radius:12px; display:flex; align-items:center; justify-content:center; margin:0 auto 16px; font-size:28px; color:#fff; }
    .auth-logo h1 { color:#e5e7eb; font-size:22px; font-weight:700; margin:0 0 8px; }
    .auth-logo p { color:#9ca3af; margin:0; font-size:13px; }
    .auth-footer { text-align:center; margin-top:20px; }
    .auth-footer a { color:#1890ff; font-size:13px; }
  `]
})
export class ForgotPasswordComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);
  private message = inject(NzMessageService);

  form = this.fb.group({
    email: ['', [Validators.required, Validators.email]]
  });
  loading = signal(false);

  onSubmit(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach(c => { c.markAsDirty(); c.updateValueAndValidity(); });
      return;
    }
    this.loading.set(true);
    this.authService.forgotPassword({ email: this.form.value.email! }).subscribe({
      next: () => {
        this.message.success('Reset code sent to your email.');
        this.router.navigate(['/auth/reset-password'], { queryParams: { email: this.form.value.email } });
      },
      error: (err: { message?: string }) => {
        this.message.error(err.message || 'Failed to send reset code');
        this.loading.set(false);
      }
    });
  }
}
