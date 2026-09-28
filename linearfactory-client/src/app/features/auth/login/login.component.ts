import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzFormModule, NzInputModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="stars-bg">
      <div class="stars"></div>
      <div class="stars2"></div>
      <div class="stars3"></div>
      <div class="auth-center">
        <div class="glass-card">
          <div class="brand">
            <div class="brand-icon">
              <span nz-icon nzType="robot" nzTheme="outline" style="font-size:26px;color:#fff;"></span>
            </div>
            <h1 class="brand-title">LinearFactory</h1>
            <p class="brand-sub">AutoLine Manufacturing MES</p>
          </div>

          <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
            <nz-form-item>
              <nz-form-label>Email Address</nz-form-label>
              <nz-form-control nzErrorTip="Please enter a valid email">
                <nz-input-group nzPrefixIcon="mail">
                  <input nz-input formControlName="email" type="email"
                    placeholder="you@autolinemfg.com" autocomplete="email">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Password</nz-form-label>
              <nz-form-control nzErrorTip="Password is required">
                <nz-input-group nzPrefixIcon="lock" [nzSuffix]="eyeToggle">
                  <input nz-input [type]="hidePassword() ? 'password' : 'text'"
                    formControlName="password" placeholder="Your password"
                    autocomplete="current-password">
                </nz-input-group>
                <ng-template #eyeToggle>
                  <span nz-icon [nzType]="hidePassword() ? 'eye-invisible' : 'eye'"
                    (click)="hidePassword.set(!hidePassword())"
                    style="cursor:pointer;color:#9ca3af;"></span>
                </ng-template>
              </nz-form-control>
            </nz-form-item>

            <div class="forgot-row">
              <a routerLink="/auth/forgot-password">Forgot Password?</a>
            </div>

            <button nz-button nzType="primary" nzBlock
              [nzLoading]="loading()" type="submit" class="sign-in-btn">
              {{ loading() ? 'Signing in...' : 'Sign In' }}
            </button>

            <div class="footer-link">
              No account? <a routerLink="/auth/register">Create Account</a>
            </div>
          </form>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .stars-bg {
      position: fixed; inset: 0;
      background: radial-gradient(ellipse at 20% 50%, rgba(24,144,255,0.05) 0%, transparent 50%),
                  radial-gradient(ellipse at 80% 20%, rgba(82,196,26,0.03) 0%, transparent 40%),
                  #0a0e17;
      overflow: hidden;
    }
    /* CSS-only star layers using box-shadow technique */
    .stars, .stars2, .stars3 {
      position: absolute; border-radius: 50%; background: transparent;
      animation: twinkle 4s infinite alternate;
    }
    .stars  { width:2px; height:2px; box-shadow:
      180px 40px #fff, 320px 110px rgba(255,255,255,0.6), 560px 80px #fff,
      720px 200px rgba(255,255,255,0.4), 900px 50px #fff, 1100px 150px rgba(255,255,255,0.7),
      1300px 90px #fff, 200px 350px rgba(255,255,255,0.5), 450px 420px #fff,
      650px 300px rgba(255,255,255,0.3), 850px 380px #fff, 1050px 280px rgba(255,255,255,0.6),
      1250px 350px #fff, 100px 600px rgba(255,255,255,0.4), 300px 550px #fff,
      500px 700px rgba(255,255,255,0.5), 750px 650px #fff, 1000px 720px rgba(255,255,255,0.3),
      1200px 600px #fff, 1400px 500px rgba(255,255,255,0.7); }
    .stars2 { width:3px; height:3px; animation-duration:6s;
      box-shadow: 60px 180px rgba(24,144,255,0.8), 250px 250px rgba(255,255,255,0.5),
      480px 130px rgba(24,144,255,0.6), 700px 320px #fff, 920px 180px rgba(255,255,255,0.4),
      1150px 290px rgba(24,144,255,0.7), 1350px 160px #fff, 80px 480px rgba(255,255,255,0.6),
      380px 560px rgba(24,144,255,0.5), 620px 490px #fff; }
    .stars3 { width:1px; height:1px; animation-duration:8s;
      box-shadow: 140px 100px rgba(255,255,255,0.3), 400px 200px rgba(255,255,255,0.5),
      600px 160px rgba(255,255,255,0.3), 800px 240px rgba(255,255,255,0.4),
      1000px 120px rgba(255,255,255,0.3), 1200px 200px rgba(255,255,255,0.5); }
    @keyframes twinkle {
      0% { opacity: 0.4; } 100% { opacity: 1; }
    }
    .auth-center {
      position: relative; z-index: 10;
      display: flex; justify-content: center; align-items: center;
      min-height: 100vh; padding: 24px;
    }
    .glass-card {
      width: 420px;
      background: rgba(10,14,23,0.85);
      backdrop-filter: blur(20px);
      -webkit-backdrop-filter: blur(20px);
      border-radius: 20px;
      border: 1px solid rgba(24,144,255,0.2);
      padding: 40px 36px;
      box-shadow: 0 8px 32px rgba(0,0,0,0.4), 0 0 0 1px rgba(255,255,255,0.04) inset;
    }
    .brand { text-align: center; margin-bottom: 36px; }
    .brand-icon {
      width: 60px; height: 60px; margin: 0 auto 16px;
      background: linear-gradient(135deg,#1890ff,#096dd9);
      border-radius: 16px;
      display: flex; align-items: center; justify-content: center;
      box-shadow: 0 4px 20px rgba(24,144,255,0.4);
    }
    .brand-title {
      margin: 0 0 6px;
      font-size: 26px; font-weight: 800;
      background: linear-gradient(135deg,#1890ff,#40a9ff);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      background-clip: text;
    }
    .brand-sub { margin: 0; color: #6b7280; font-size: 13px; }
    .forgot-row { display: flex; justify-content: flex-end; margin-bottom: 16px; }
    .forgot-row a { color: #1890ff; font-size: 13px; }
    .sign-in-btn {
      height: 44px !important;
      background: linear-gradient(135deg,#1890ff,#096dd9) !important;
      border: none !important;
      border-radius: 10px !important;
      font-size: 15px !important;
      font-weight: 600 !important;
      box-shadow: 0 4px 16px rgba(24,144,255,0.4) !important;
      transition: all 0.2s ease !important;
    }
    .sign-in-btn:hover { transform: translateY(-1px); box-shadow: 0 6px 20px rgba(24,144,255,0.5) !important; }
    .footer-link { text-align: center; margin-top: 20px; color: #6b7280; font-size: 13px; }
    .footer-link a { color: #1890ff; }
  `]
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);
  private message = inject(NzMessageService);

  form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });

  loading = signal(false);
  hidePassword = signal(true);

  onSubmit(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach(c => { c.markAsDirty(); c.updateValueAndValidity(); });
      return;
    }
    this.loading.set(true);
    this.authService.login(this.form.value as { email: string; password: string }).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err: { message?: string }) => {
        this.message.error(err.message || 'Login failed');
        this.loading.set(false);
      }
    });
  }
}
