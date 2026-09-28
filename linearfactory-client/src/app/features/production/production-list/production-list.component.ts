import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ProductionOrderService } from '../../../core/services/production-order.service';
import { ProductionOrder } from '../../../core/models/production.model';

const STATUS_TABS = ['All', 'Pending', 'InProgress', 'Completed', 'Cancelled'];

@Component({
  selector: 'app-production-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule,
    NzTagModule, NzIconModule, NzCardModule, NzTabsModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Assembly Line Control</h1>
      </div>

      <nz-card style="margin-bottom:16px;">
        <input nz-input placeholder="Search by order # or product..."
          [ngModel]="searchText()"
          (ngModelChange)="searchText.set($event)"
          style="width:280px;">
      </nz-card>

      <nz-card>
        <nz-tabs [nzSelectedIndex]="selectedTab()" (nzSelectedIndexChange)="selectedTab.set($event)">
          @for (tab of tabs; track tab) {
            <nz-tab [nzTitle]="tab">
              <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
                nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
                <thead>
                  <tr>
                    <th>Order #</th>
                    <th>Vehicle Model</th>
                    <th nzAlign="center">Qty</th>
                    <th>Technician</th>
                    <th nzAlign="center">Status</th>
                    <th>Due Date</th>
                  </tr>
                </thead>
                <tbody>
                  @for (row of table.data; track row.id) {
                    <tr>
                      <td style="color:#1890ff;font-weight:600;font-family:monospace;">{{ row.orderNumber }}</td>
                      <td style="color:#e5e7eb;font-weight:500;">{{ row.productName ?? '—' }}</td>
                      <td nzAlign="center" style="color:#9ca3af;">{{ row.quantity }}</td>
                      <td style="color:#9ca3af;">{{ row.employeeName ?? '—' }}</td>
                      <td nzAlign="center">
                        <nz-tag [nzColor]="getStatusColor(row.status)">{{ row.status }}</nz-tag>
                      </td>
                      <td [style.color]="isPastDue(row.plannedEndDate) ? '#ff4d4f' : '#9ca3af'">
                        {{ row.plannedEndDate | date:'mediumDate' }}
                        @if (isPastDue(row.plannedEndDate) && row.status !== 'Completed') {
                          <nz-tag nzColor="error" style="margin-left:4px;">Overdue</nz-tag>
                        }
                      </td>
                    </tr>
                  }
                </tbody>
              </nz-table>
            </nz-tab>
          }
        </nz-tabs>
      </nz-card>
    </div>
  `
})
export class ProductionListComponent implements OnInit {
  private svc = inject(ProductionOrderService);
  private message = inject(NzMessageService);

  tabs = STATUS_TABS;
  data = signal<ProductionOrder[]>([]);
  loading = signal(false);
  searchText = signal('');
  selectedTab = signal(0);

  filteredData = computed(() => {
    let result = this.data();
    const tabStatus = this.tabs[this.selectedTab()];
    if (tabStatus !== 'All') result = result.filter(x => x.status === tabStatus);
    const search = this.searchText().toLowerCase();
    if (search) result = result.filter(x =>
      x.orderNumber.toLowerCase().includes(search) ||
      (x.productName ?? '').toLowerCase().includes(search)
    );
    return result;
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load assembly orders'); this.loading.set(false); }
    });
  }

  getStatusColor(status: string): string {
    const map: Record<string, string> = {
      Pending: 'warning', InProgress: 'processing',
      Completed: 'success', Cancelled: 'error', Draft: 'default'
    };
    return map[status] ?? 'default';
  }

  isPastDue(date: string): boolean {
    return new Date(date) < new Date();
  }
}
