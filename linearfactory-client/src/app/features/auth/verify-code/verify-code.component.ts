import { Component, OnInit, OnDestroy, inject, signal, ViewChild, ElementRef, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-verify-code',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, NzButtonModule, NzIconModule],
  template: `
    <div class="grid-bg">
      <div class="auth-center">
        <div class="glass-card">
          <div class="brand">
            <div class="brand-icon">
              <span nz-icon nzType="mail" nzTheme="outline" style="font-size:26px;color:#fff;"></span>
            </div>
            <h1 class="brand-title">Verify Your Email</h1>
            <p class="brand-sub">Enter the 6-digit code sent to<br><strong style="color:#e5e7eb;">{{ email }}</strong></p>
          </div>

          <div class="digit-row">
            @for (i of indices; track i) {
              <input
                class="digit-input"
                [id]="'digit-' + i"
                type="text"
                inputmode="numeric"
                maxlength="1"
                [value]="digits()[i]"
                (input)="onInput($event, i)"
                (keydown)="onKeyDown($event, i)"
                (paste)="onPaste($event)"
                autocomplete="off">
            }
          </div>

          @if (errorMsg()) {
            <div class="error-msg">{{ errorMsg() }}</div>
          }

          <button nz-button nzType="primary" nzBlock
            [nzLoading]="loading()" (click)="submit()" class="verify-btn"
            [disabled]="digits().join('').length < 6">
            {{ loading() ? 'Verifying...' : 'Verify Email' }}
          </button>

          <button nz-button nzBlock type="button" class="resend-btn"
            (click)="resendCode()" [disabled]="countdown() > 0">
            {{ countdown() > 0 ? 'Resend Code (' + countdown() + 's)' : 'Resend Code' }}
          </button>

          <div class="footer-link">
            <a routerLink="/auth/login">
              <span nz-icon nzType="arrow-left"></span> Back to Sign In
            </a>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .grid-bg {
      position: fixed; inset: 0; overflow: hidden;
      background:
        repeating-linear-gradient(0deg, transparent, transparent 39px, rgba(24,144,255,0.04) 39px, rgba(24,144,255,0.04) 40px),
        repeating-linear-gradient(90deg, transparent, transparent 39px, rgba(24,144,255,0.04) 39px, rgba(24,144,255,0.04) 40px),
        #0a0e17;
    }
    .auth-center { position:relative; z-index:10; display:flex; justify-content:center; align-items:center; min-height:100vh; padding:24px; }
    .glass-card {
      width: 440px;
      background: rgba(10,14,23,0.88);
      backdrop-filter: blur(20px);
      -webkit-backdrop-filter: blur(20px);
      border-radius: 20px;
      border: 1px solid rgba(24,144,255,0.2);
      padding: 40px 36px;
      box-shadow: 0 8px 40px rgba(0,0,0,0.5);
    }
    .brand { text-align:center; margin-bottom:32px; }
    .brand-icon { width:60px; height:60px; margin:0 auto 16px; background:linear-gradient(135deg,#1890ff,#096dd9); border-radius:16px; display:flex; align-items:center; justify-content:center; box-shadow:0 4px 20px rgba(24,144,255,0.4); }
    .brand-title { margin:0 0 10px; font-size:22px; font-weight:800; color:#e5e7eb; }
    .brand-sub { margin:0; color:#9ca3af; font-size:13px; line-height:1.6; }
    .digit-row { display:flex; justify-content:center; gap:10px; margin-bottom:24px; }
    .digit-input {
      width:52px; height:64px;
      text-align:center; font-size:28px; font-weight:700;
      color:#e5e7eb;
      background: rgba(255,255,255,0.04);
      border: 2px solid rgba(255,255,255,0.1);
      border-radius: 8px;
      outline: none;
      transition: border-color 0.2s, box-shadow 0.2s;
      caret-color: #1890ff;
    }
    .digit-input:focus {
      border-color: #1890ff;
      box-shadow: 0 0 0 3px rgba(24,144,255,0.15);
    }
    .error-msg { color:#ff4d4f; font-size:13px; text-align:center; margin-bottom:16px; }
    .verify-btn { height:44px !important; background:linear-gradient(135deg,#1890ff,#096dd9) !important; border:none !important; border-radius:10px !important; font-size:15px !important; font-weight:600 !important; margin-bottom:12px; box-shadow:0 4px 16px rgba(24,144,255,0.4) !important; }
    .resend-btn { height:40px !important; border-radius:10px !important; background:rgba(255,255,255,0.04) !important; border:1px solid rgba(255,255,255,0.1) !important; color:#9ca3af !important; }
    .footer-link { text-align:center; margin-top:20px; }
    .footer-link a { color:#1890ff; font-size:13px; }
  `]
})
export class VerifyCodeComponent implements OnInit, OnDestroy {
  private authService = inject(AuthService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private message = inject(NzMessageService);

  email = '';
  loading = signal(false);
  countdown = signal(60);
  errorMsg = signal('');
  digits = signal<string[]>(['', '', '', '', '', '']);
  indices = [0, 1, 2, 3, 4, 5];
  private timer: ReturnType<typeof setInterval> | null = null;

  ngOnInit(): void {
    this.email = this.route.snapshot.queryParamMap.get('email') ?? '';
    this.startCountdown();
    // Focus first input after render
    setTimeout(() => this.focusInput(0), 100);
  }

  ngOnDestroy(): void {
    if (this.timer) clearInterval(this.timer);
  }

  private startCountdown(): void {
    this.countdown.set(60);
    this.timer = setInterval(() => {
      const current = this.countdown();
      if (current <= 1) {
        this.countdown.set(0);
        if (this.timer) { clearInterval(this.timer); this.timer = null; }
      } else {
        this.countdown.set(current - 1);
      }
    }, 1000);
  }

  private focusInput(index: number): void {
    const el = document.getElementById(`digit-${index}`);
    if (el) (el as HTMLInputElement).focus();
  }

  onInput(event: Event, index: number): void {
    const input = event.target as HTMLInputElement;
    const val = input.value.replace(/[^0-9]/g, '');
    input.value = val ? val[val.length - 1] : '';
    const updated = [...this.digits()];
    updated[index] = input.value;
    this.digits.set(updated);
    this.errorMsg.set('');
    if (input.value && index < 5) {
      this.focusInput(index + 1);
    }
    if (this.digits().join('').length === 6) {
      this.submit();
    }
  }

  onKeyDown(event: KeyboardEvent, index: number): void {
    if (event.key === 'Backspace') {
      const updated = [...this.digits()];
      if (updated[index]) {
        updated[index] = '';
        this.digits.set(updated);
      } else if (index > 0) {
        const prev = [...this.digits()];
        prev[index - 1] = '';
        this.digits.set(prev);
        this.focusInput(index - 1);
      }
    } else if (event.key === 'ArrowLeft' && index > 0) {
      this.focusInput(index - 1);
    } else if (event.key === 'ArrowRight' && index < 5) {
      this.focusInput(index + 1);
    }
  }

  onPaste(event: ClipboardEvent): void {
    event.preventDefault();
    const pasted = (event.clipboardData?.getData('text') ?? '').replace(/[^0-9]/g, '').slice(0, 6);
    const updated = ['', '', '', '', '', ''];
    for (let i = 0; i < pasted.length; i++) updated[i] = pasted[i];
    this.digits.set(updated);
    const nextEmpty = updated.findIndex(d => !d);
    this.focusInput(nextEmpty === -1 ? 5 : nextEmpty);
    if (pasted.length === 6) this.submit();
  }

  submit(): void {
    const code = this.digits().join('');
    if (code.length < 6 || !this.email) return;
    this.loading.set(true);
    this.errorMsg.set('');
    this.authService.verifyEmail({ email: this.email, code }).subscribe({
      next: () => {
        this.message.success('Email verified! You can now sign in.');
        this.router.navigate(['/auth/login']);
      },
      error: (err: { message?: string }) => {
        this.errorMsg.set(err.message ?? 'Invalid code. Please try again.');
        this.loading.set(false);
        this.digits.set(['', '', '', '', '', '']);
        setTimeout(() => this.focusInput(0), 50);
      }
    });
  }

  resendCode(): void {
    if (!this.email || this.countdown() > 0) return;
    this.authService.resendCode({ email: this.email }).subscribe({
      next: () => {
        this.message.success('A new code has been sent.');
        this.startCountdown();
      },
      error: () => this.message.error('Could not resend code.')
    });
  }
}
