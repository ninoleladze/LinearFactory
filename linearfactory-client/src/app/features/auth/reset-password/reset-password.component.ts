import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../../core/services/auth.service';

function passwordMatch(control: AbstractControl) {
  const pass = control.get('newPassword')?.value;
  const confirm = control.get('confirmPassword')?.value;
  return pass === confirm ? null : { mismatch: true };
}

@Component({
  selector: 'app-reset-password',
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
            <span nz-icon nzType="lock" nzTheme="outline"></span>
          </div>
          <h1>Reset Password</h1>
          <p>Enter the code sent to <strong>{{ email }}</strong></p>
        </div>
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <nz-form-item>
            <nz-form-label nzRequired>Reset Code</nz-form-label>
            <nz-form-control nzErrorTip="Please enter the 6-digit code">
              <nz-input-group nzPrefixIcon="number">
                <input nz-input formControlName="code" maxlength="6" placeholder="000000" style="letter-spacing:8px;font-size:18px;font-weight:700;text-align:center;">
              </nz-input-group>
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label nzRequired>New Password</nz-form-label>
            <nz-form-control nzErrorTip="At least 8 characters required">
              <nz-input-group nzPrefixIcon="lock">
                <input nz-input type="password" formControlName="newPassword" placeholder="Min 8 characters">
              </nz-input-group>
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label nzRequired>Confirm Password</nz-form-label>
            <nz-form-control [nzErrorTip]="form.hasError('mismatch') ? 'Passwords do not match' : 'Required'">
              <nz-input-group nzPrefixIcon="lock">
                <input nz-input type="password" formControlName="confirmPassword" placeholder="Repeat new password">
              </nz-input-group>
            </nz-form-control>
          </nz-form-item>
          <button nz-button nzType="primary" nzBlock [nzLoading]="loading()" type="submit">
            {{ loading() ? 'Resetting...' : 'Reset Password' }}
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
    .auth-card { width:440px; background:#1a2332; border:1px solid rgba(255,255,255,0.08); border-radius:16px; }
    .auth-logo { text-align:center; margin-bottom:32px; }
    .logo-icon { width:56px; height:56px; background:linear-gradient(135deg,#1890ff,#096dd9); border-radius:12px; display:flex; align-items:center; justify-content:center; margin:0 auto 16px; font-size:28px; color:#fff; }
    .auth-logo h1 { color:#e5e7eb; font-size:22px; font-weight:700; margin:0 0 8px; }
    .auth-logo p { color:#9ca3af; margin:0; font-size:13px; }
    .auth-logo p strong { color:#e5e7eb; }
    .auth-footer { text-align:center; margin-top:20px; }
    .auth-footer a { color:#1890ff; font-size:13px; }
  `]
})
export class ResetPasswordComponent implements OnInit {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private message = inject(NzMessageService);

  form = this.fb.group({
    code: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required]
  }, { validators: passwordMatch });
  email = '';
  loading = signal(false);

  ngOnInit(): void {
    this.email = this.route.snapshot.queryParamMap.get('email') || '';
  }

  onSubmit(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach(c => { c.markAsDirty(); c.updateValueAndValidity(); });
      return;
    }
    this.loading.set(true);
    this.authService.resetPassword({
      email: this.email,
      code: this.form.value.code!,
      newPassword: this.form.value.newPassword!,
      confirmPassword: this.form.value.confirmPassword!
    }).subscribe({
      next: () => {
        this.message.success('Password reset successfully. Please sign in.');
        this.router.navigate(['/auth/login']);
      },
      error: (err: { message?: string }) => {
        this.message.error(err.message || 'Reset failed');
        this.loading.set(false);
      }
    });
  }
}
