import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SalesOrderService } from '../../../core/services/sales-order.service';
import { SalesOrder } from '../../../core/models/sales.model';

const STATUS_TABS = ['All', 'Draft', 'Confirmed', 'Processing', 'Shipped', 'Delivered', 'Cancelled'];

@Component({
  selector: 'app-sales-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule,
    NzTagModule, NzIconModule, NzPopconfirmModule, NzCardModule, NzTabsModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Dealer Orders</h1>
        <button class="new-order-btn" nz-button nzType="primary">
          <span nz-icon nzType="plus"></span> New Order
        </button>
      </div>

      <nz-card style="margin-bottom:16px;">
        <input nz-input placeholder="Search by order # or dealer..."
          [ngModel]="searchText()"
          (ngModelChange)="searchText.set($event)"
          style="width:280px;">
      </nz-card>

      <nz-card>
        <nz-tabs [nzSelectedIndex]="selectedTab()" (nzSelectedIndexChange)="selectedTab.set($event)">
          @for (tab of tabs; track tab) {
            <nz-tab [nzTitle]="getTabTitle(tab)">
              <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
                nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
                <thead>
                  <tr>
                    <th>Order #</th>
                    <th>Dealer</th>
                    <th>Date</th>
                    <th nzAlign="center">Status</th>
                    <th nzAlign="right">Total</th>
                    <th nzAlign="center">Actions</th>
                  </tr>
                </thead>
                <tbody>
                  @for (row of table.data; track row.id) {
                    <tr>
                      <td style="color:#1890ff;font-weight:600;font-family:monospace;">{{ row.orderNumber }}</td>
                      <td style="color:#e5e7eb;">{{ row.customerName ?? '—' }}</td>
                      <td style="color:#9ca3af;">{{ row.orderDate | date:'mediumDate' }}</td>
                      <td nzAlign="center">
                        <nz-tag [nzColor]="getStatusColor(row.status)">{{ row.status }}</nz-tag>
                      </td>
                      <td nzAlign="right" style="color:#52c41a;font-weight:600;">
                        ₾{{ row.totalAmount | number:'1.2-2' }}
                      </td>
                      <td nzAlign="center">
                        <button nz-button nzType="text" nzSize="small" nzDanger
                          nz-popconfirm nzPopconfirmTitle="Cancel this order?"
                          (nzOnConfirm)="delete(row.id)">
                          <span nz-icon nzType="delete"></span>
                        </button>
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
  `,
  styles: [`
    .new-order-btn {
      background: linear-gradient(135deg,#fa8c16,#d46b08) !important;
      border: none !important;
      box-shadow: 0 4px 12px rgba(250,140,22,0.35) !important;
    }
  `]
})
export class SalesListComponent implements OnInit {
  private svc = inject(SalesOrderService);
  private message = inject(NzMessageService);

  tabs = STATUS_TABS;
  data = signal<SalesOrder[]>([]);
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
      (x.customerName ?? '').toLowerCase().includes(search)
    );
    return result;
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load orders'); this.loading.set(false); }
    });
  }

  getStatusColor(status: string): string {
    const map: Record<string, string> = {
      Draft: 'default', Confirmed: 'processing', Processing: 'blue',
      Shipped: 'cyan', Delivered: 'success', Cancelled: 'error'
    };
    return map[status] ?? 'default';
  }

  getTabTitle(tab: string): string {
    if (tab === 'All') return `All (${this.data().length})`;
    const count = this.data().filter(x => x.status === tab).length;
    return count > 0 ? `${tab} (${count})` : tab;
  }

  delete(id: number): void {
    this.svc.delete(id).subscribe({
      next: () => { this.data.update(d => d.filter(x => x.id !== id)); this.message.success('Order cancelled'); },
      error: () => this.message.error('Action failed')
    });
  }
}
