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
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzMessageService } from 'ng-zorro-antd/message';
import { InvoiceService } from '../../../core/services/invoice.service';
import { Invoice, InvoiceStatus } from '../../../core/models/invoice.model';

const STATUS_TABS: Array<InvoiceStatus | 'All'> = ['All', InvoiceStatus.Draft, InvoiceStatus.Sent, InvoiceStatus.Paid, InvoiceStatus.Overdue];

@Component({
  selector: 'app-invoice-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule,
    NzTagModule, NzIconModule, NzCardModule, NzTabsModule, NzBadgeModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Billing Center</h1>
      </div>

      <nz-card style="margin-bottom:16px;">
        <input nz-input placeholder="Search by invoice # or dealer..."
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
                    <th>Invoice #</th>
                    <th>Dealer</th>
                    <th>Issue Date</th>
                    <th>Due Date</th>
                    <th nzAlign="center">Status</th>
                    <th nzAlign="right">Total</th>
                    <th nzAlign="right">Paid</th>
                    <th nzAlign="right">Balance</th>
                  </tr>
                </thead>
                <tbody>
                  @for (row of table.data; track row.id) {
                    <tr>
                      <td style="color:#1890ff;font-weight:600;font-family:monospace;">{{ row.invoiceNumber }}</td>
                      <td style="color:#e5e7eb;">{{ row.customerName ?? '—' }}</td>
                      <td style="color:#9ca3af;">{{ row.issueDate | date:'mediumDate' }}</td>
                      <td [style.color]="isPastDue(row) ? '#ff4d4f' : '#9ca3af'">{{ row.dueDate | date:'mediumDate' }}</td>
                      <td nzAlign="center">
                        <nz-tag [nzColor]="getStatusColor(row.status)">{{ row.status }}</nz-tag>
                      </td>
                      <td nzAlign="right" style="color:#e5e7eb;">₾{{ row.totalAmount | number:'1.2-2' }}</td>
                      <td nzAlign="right" style="color:#52c41a;">₾{{ row.paidAmount | number:'1.2-2' }}</td>
                      <td nzAlign="right" [style.color]="getBalance(row) > 0 ? '#ff4d4f' : '#9ca3af'">
                        ₾{{ getBalance(row) | number:'1.2-2' }}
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
export class InvoiceListComponent implements OnInit {
  private svc = inject(InvoiceService);
  private message = inject(NzMessageService);

  tabs = STATUS_TABS;
  data = signal<Invoice[]>([]);
  loading = signal(false);
  searchText = signal('');
  selectedTab = signal(0);

  overdueCount = computed(() => this.data().filter(x => x.status === InvoiceStatus.Overdue).length);

  filteredData = computed(() => {
    let result = this.data();
    const tabStatus = this.tabs[this.selectedTab()];
    if (tabStatus !== 'All') result = result.filter(x => x.status === tabStatus);
    const search = this.searchText().toLowerCase();
    if (search) result = result.filter(x =>
      x.invoiceNumber.toLowerCase().includes(search) ||
      (x.customerName ?? '').toLowerCase().includes(search)
    );
    return result;
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load invoices'); this.loading.set(false); }
    });
  }

  getStatusColor(status: InvoiceStatus): string {
    const map: Record<string, string> = {
      Draft: 'default', Sent: 'processing', Paid: 'success', Overdue: 'error', Cancelled: 'default'
    };
    return map[status] ?? 'default';
  }

  getBalance(inv: Invoice): number {
    return inv.totalAmount - inv.paidAmount;
  }

  isPastDue(inv: Invoice): boolean {
    return inv.status !== InvoiceStatus.Paid && new Date(inv.dueDate) < new Date();
  }

  getTabTitle(tab: InvoiceStatus | 'All'): string {
    if (tab === 'All') return `All (${this.data().length})`;
    const count = this.data().filter(x => x.status === tab).length;
    if (tab === InvoiceStatus.Overdue && count > 0) return `Overdue (${count})`;
    return count > 0 ? `${tab} (${count})` : tab;
  }
}
