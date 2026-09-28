import { Component, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';

@Component({
  selector: 'app-page-header',
  standalone: true,
  imports: [CommonModule, NzPageHeaderModule],
  template: `
    <nz-page-header [nzTitle]="title()" [nzSubtitle]="subtitle()">
      <nz-page-header-extra><ng-content></ng-content></nz-page-header-extra>
    </nz-page-header>
  `
})
export class PageHeaderComponent {
  title = input.required<string>();
  subtitle = input<string>('');
}
