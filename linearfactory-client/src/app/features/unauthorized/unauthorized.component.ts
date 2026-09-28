import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-unauthorized',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `<div class="page-container"><h1>Unauthorized</h1><a routerLink="/dashboard">Go to Dashboard</a></div>`
})
export class UnauthorizedComponent {}
