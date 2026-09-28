import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-loading-spinner',
  standalone: true,
  imports: [CommonModule],
  template: `<div class="spinner"></div>`,
  styles: [`.spinner { width:40px; height:40px; border:3px solid rgba(24,144,255,0.2); border-top-color:#1890ff; border-radius:50%; animation:spin 0.8s linear infinite; } @keyframes spin { to { transform:rotate(360deg); } }`]
})
export class LoadingSpinnerComponent {}
