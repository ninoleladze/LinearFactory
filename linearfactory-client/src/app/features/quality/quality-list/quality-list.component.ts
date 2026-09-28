import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';
import { NzMessageService } from 'ng-zorro-antd/message';
import { QualityService } from '../../../core/services/quality.service';
import { QualityInspection } from '../../../core/models/quality.model';

@Component({
  selector: 'app-quality-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule,
    NzTagModule, NzIconModule, NzCardModule, NzStatisticModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>QC Inspection Lab</h1>
      </div>

      <!-- Summary stats -->
      <div class="stats-grid" style="grid-template-columns:repeat(4,1fr);margin-bottom:24px;">
        <nz-card>
          <nz-statistic nzTitle="Total Inspections" [nzValue]="data().length"
            [nzValueStyle]="{ color: '#e5e7eb' }"></nz-statistic>
        </nz-card>
        <nz-card>
          <nz-statistic nzTitle="Pass Rate" [nzValue]="passRate()" nzSuffix="%"
            [nzValueStyle]="{ color: '#52c41a' }"></nz-statistic>
        </nz-card>
        <nz-card>
          <nz-statistic nzTitle="Failed" [nzValue]="failedCount()"
            [nzValueStyle]="{ color: failedCount() > 0 ? '#ff4d4f' : '#e5e7eb' }"></nz-statistic>
        </nz-card>
        <nz-card>
          <nz-statistic nzTitle="Pending Review" [nzValue]="pendingCount()"
            [nzValueStyle]="{ color: pendingCount() > 0 ? '#fa8c16' : '#e5e7eb' }"></nz-statistic>
        </nz-card>
      </div>

      <nz-card style="margin-bottom:16px;">
        <input nz-input placeholder="Search by inspector or order..."
          [ngModel]="searchText()"
          (ngModelChange)="searchText.set($event)"
          style="width:280px;">
      </nz-card>

      <nz-card>
        <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
          nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
          <thead>
            <tr>
              <th>ID</th>
              <th>Assembly Order</th>
              <th>Inspector</th>
              <th>Date</th>
              <th nzAlign="center">Result</th>
              <th>Notes</th>
            </tr>
          </thead>
          <tbody>
            @for (row of table.data; track row.id) {
              <tr>
                <td style="color:#1890ff;font-family:monospace;font-size:12px;">#{{ row.id }}</td>
                <td style="color:#9ca3af;">Order #{{ row.productionOrderId }}</td>
                <td style="color:#e5e7eb;">{{ row.inspectorName ?? '—' }}</td>
                <td style="color:#9ca3af;">{{ row.inspectionDate | date:'mediumDate' }}</td>
                <td nzAlign="center">
                  @if (row.result) {
                    <nz-tag [nzColor]="getResultColor(row.result)">{{ row.result }}</nz-tag>
                  } @else {
                    <nz-tag nzColor="default">Pending</nz-tag>
                  }
                </td>
                <td style="color:#6b7280;font-size:12px;">{{ row.notes ?? '—' }}</td>
              </tr>
            }
          </tbody>
        </nz-table>
      </nz-card>
    </div>
  `
})
export class QualityListComponent implements OnInit {
  private svc = inject(QualityService);
  private message = inject(NzMessageService);

  data = signal<QualityInspection[]>([]);
  loading = signal(false);
  searchText = signal('');

  filteredData = computed(() => {
    const search = this.searchText().toLowerCase();
    if (!search) return this.data();
    return this.data().filter(x =>
      (x.inspectorName ?? '').toLowerCase().includes(search)
    );
  });

  passRate = computed(() => {
    const d = this.data();
    if (!d.length) return 0;
    const passed = d.filter(x => x.result === 'Passed').length;
    return Math.round((passed / d.length) * 100);
  });

  failedCount = computed(() => this.data().filter(x => x.result === 'Failed').length);
  pendingCount = computed(() => this.data().filter(x => x.result === 'NeedsReview' || !x.result).length);

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getByOrder(0).subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
  }

  getResultColor(result: string): string {
    const map: Record<string, string> = {
      Passed: 'success', Failed: 'error', NeedsReview: 'warning'
    };
    return map[result] ?? 'default';
  }
}
