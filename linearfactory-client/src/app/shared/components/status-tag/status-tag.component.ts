import { Component, computed, input } from '@angular/core';
import { NzTagModule } from 'ng-zorro-antd/tag';

// Pattern: Strategy — color mapping strategy applied per status value
const statusColorMap: Record<string, string> = {
  active: 'success', inactive: 'default',
  running: 'success', idle: 'warning',
  maintenance: 'processing', offline: 'error',
  pending: 'warning', inprogress: 'processing',
  completed: 'success', cancelled: 'error',
  draft: 'default', sent: 'processing',
  paid: 'success', overdue: 'error',
  preparing: 'processing', shipped: 'cyan',
  intransit: 'orange', delivered: 'success',
  passed: 'success', failed: 'error',
  needsreview: 'warning', confirmed: 'processing',
  processing: 'blue', low: 'warning', critical: 'error', ok: 'success'
};

@Component({
  selector: 'app-status-tag',
  standalone: true,
  imports: [NzTagModule],
  template: `<nz-tag [nzColor]="color()">{{ label() }}</nz-tag>`
})
export class StatusTagComponent {
  status = input.required<string>();
  color = computed(() => statusColorMap[this.status().toLowerCase().replace(/\s/g, '')] ?? 'default');
  label = computed(() => this.status());
}
