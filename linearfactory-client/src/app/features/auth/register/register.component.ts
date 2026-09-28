import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../../core/services/auth.service';

function passwordMatch(control: AbstractControl) {
  const pass = control.get('password')?.value;
  const confirm = control.get('confirmPassword')?.value;
  return pass === confirm ? null : { mismatch: true };
}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzFormModule, NzInputModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="stars-bg">
      <div class="stars"></div>
      <div class="stars2"></div>
      <div class="auth-center">
        <div class="glass-card">
          <div class="brand">
            <div class="brand-icon">
              <span nz-icon nzType="robot" nzTheme="outline" style="font-size:26px;color:#fff;"></span>
            </div>
            <h1 class="brand-title">Create Account</h1>
            <p class="brand-sub">Join LinearFactory MES Platform</p>
          </div>

          <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
            <nz-form-item>
              <nz-form-label>Full Name</nz-form-label>
              <nz-form-control nzErrorTip="Full name is required">
                <nz-input-group nzPrefixIcon="user">
                  <input nz-input formControlName="fullName" placeholder="John Doe">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Email Address</nz-form-label>
              <nz-form-control nzErrorTip="Please enter a valid email">
                <nz-input-group nzPrefixIcon="mail">
                  <input nz-input formControlName="email" type="email" placeholder="you@autolinemfg.com">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Password</nz-form-label>
              <nz-form-control nzErrorTip="At least 8 characters required">
                <nz-input-group nzPrefixIcon="lock">
                  <input nz-input type="password" formControlName="password" placeholder="Min 8 characters">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Confirm Password</nz-form-label>
              <nz-form-control [nzErrorTip]="form.hasError('mismatch') ? 'Passwords do not match' : 'Required'">
                <nz-input-group nzPrefixIcon="lock">
                  <input nz-input type="password" formControlName="confirmPassword" placeholder="Repeat password">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <button nz-button nzType="primary" nzBlock
              [nzLoading]="loading()" type="submit" class="register-btn">
              {{ loading() ? 'Creating Account...' : 'Create Account' }}
            </button>

            <div class="footer-link">
              Already have an account? <a routerLink="/auth/login">Sign In</a>
            </div>
          </form>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .stars-bg {
      position: fixed; inset: 0;
      background: radial-gradient(ellipse at 80% 50%, rgba(24,144,255,0.05) 0%, transparent 50%),
                  radial-gradient(ellipse at 20% 20%, rgba(82,196,26,0.03) 0%, transparent 40%),
                  #0a0e17;
      overflow: hidden;
    }
    .stars  { position:absolute; border-radius:50%; background:transparent; animation:twinkle 4s infinite alternate;
      width:2px; height:2px; box-shadow:
        120px 80px #fff, 280px 160px rgba(255,255,255,0.5), 480px 60px #fff,
        640px 220px rgba(255,255,255,0.4), 820px 90px #fff, 1020px 180px rgba(255,255,255,0.7),
        1220px 120px #fff, 170px 400px rgba(255,255,255,0.5), 390px 470px #fff,
        600px 350px rgba(255,255,255,0.3), 800px 420px #fff, 1000px 320px rgba(255,255,255,0.6); }
    .stars2 { position:absolute; border-radius:50%; background:transparent; animation:twinkle 6s infinite alternate;
      width:3px; height:3px; box-shadow:
        80px 200px rgba(24,144,255,0.7), 240px 300px rgba(255,255,255,0.5),
        460px 150px rgba(24,144,255,0.5), 680px 360px #fff, 900px 200px rgba(255,255,255,0.4); }
    @keyframes twinkle { 0% { opacity:0.3; } 100% { opacity:0.9; } }
    .auth-center { position:relative; z-index:10; display:flex; justify-content:center; align-items:center; min-height:100vh; padding:24px; }
    .glass-card {
      width: 460px;
      background: rgba(10,14,23,0.85);
      backdrop-filter: blur(20px);
      -webkit-backdrop-filter: blur(20px);
      border-radius: 20px;
      border: 1px solid rgba(24,144,255,0.2);
      padding: 40px 36px;
      box-shadow: 0 8px 32px rgba(0,0,0,0.4), 0 0 0 1px rgba(255,255,255,0.04) inset;
    }
    .brand { text-align:center; margin-bottom:32px; }
    .brand-icon { width:60px; height:60px; margin:0 auto 16px; background:linear-gradient(135deg,#1890ff,#096dd9); border-radius:16px; display:flex; align-items:center; justify-content:center; box-shadow:0 4px 20px rgba(24,144,255,0.4); }
    .brand-title { margin:0 0 6px; font-size:24px; font-weight:800; background:linear-gradient(135deg,#1890ff,#40a9ff); -webkit-background-clip:text; -webkit-text-fill-color:transparent; background-clip:text; }
    .brand-sub { margin:0; color:#6b7280; font-size:13px; }
    .register-btn { height:44px !important; background:linear-gradient(135deg,#1890ff,#096dd9) !important; border:none !important; border-radius:10px !important; font-size:15px !important; font-weight:600 !important; box-shadow:0 4px 16px rgba(24,144,255,0.4) !important; }
    .footer-link { text-align:center; margin-top:20px; color:#6b7280; font-size:13px; }
    .footer-link a { color:#1890ff; }
  `]
})
export class RegisterComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);
  private message = inject(NzMessageService);

  form = this.fb.group({
    fullName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required]
  }, { validators: passwordMatch });

  loading = signal(false);

  onSubmit(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach(c => { c.markAsDirty(); c.updateValueAndValidity(); });
      return;
    }
    this.loading.set(true);
    const { fullName, email, password, confirmPassword } = this.form.value;
    this.authService.register({
      fullName: fullName!,
      email: email!,
      password: password!,
      confirmPassword: confirmPassword!
    }).subscribe({
      next: () => this.router.navigate(['/auth/verify-email'], { queryParams: { email } }),
      error: (err: { message?: string }) => {
        this.message.error(err.message || 'Registration failed');
        this.loading.set(false);
      }
    });
  }
}
