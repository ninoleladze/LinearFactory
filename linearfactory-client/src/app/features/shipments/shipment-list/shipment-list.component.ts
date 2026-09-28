import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ShipmentService } from '../../../core/services/shipment.service';
import { Shipment, ShipmentStatus } from '../../../core/models/shipment.model';

@Component({
  selector: 'app-shipment-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule,
    NzTagModule, NzIconModule, NzCardModule, NzSwitchModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Dispatch &amp; Logistics</h1>
      </div>

      <nz-card style="margin-bottom:16px;">
        <div style="display:flex;gap:16px;flex-wrap:wrap;align-items:center;">
          <input nz-input placeholder="Search by shipment ID or tracking..."
            [ngModel]="searchText()"
            (ngModelChange)="searchText.set($event)"
            style="width:280px;">
          <div style="display:flex;align-items:center;gap:8px;">
            <nz-switch
              [ngModel]="activeOnly()"
              (ngModelChange)="activeOnly.set($event)">
            </nz-switch>
            <span style="color:#9ca3af;font-size:13px;">Active only</span>
          </div>
        </div>
      </nz-card>

      <nz-card>
        <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
          nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
          <thead>
            <tr>
              <th>Shipment ID</th>
              <th>Order #</th>
              <th>Carrier</th>
              <th>Tracking #</th>
              <th nzAlign="center">Status</th>
              <th>Shipped Date</th>
              <th>Est. Delivery</th>
            </tr>
          </thead>
          <tbody>
            @for (row of table.data; track row.id) {
              <tr>
                <td style="color:#1890ff;font-weight:600;font-family:monospace;">#{{ row.id }}</td>
                <td style="color:#9ca3af;">{{ row.orderNumber ?? ('SO-' + row.salesOrderId) }}</td>
                <td style="color:#9ca3af;">{{ row.carrier ?? '—' }}</td>
                <td style="color:#6b7280;font-family:monospace;font-size:12px;">{{ row.trackingNumber ?? '—' }}</td>
                <td nzAlign="center">
                  <nz-tag [nzColor]="getStatusColor(row.status)">{{ row.status }}</nz-tag>
                </td>
                <td style="color:#9ca3af;">{{ row.shippedDate ? (row.shippedDate | date:'mediumDate') : '—' }}</td>
                <td style="color:#9ca3af;">{{ row.estimatedDelivery ? (row.estimatedDelivery | date:'mediumDate') : '—' }}</td>
              </tr>
            }
          </tbody>
        </nz-table>
      </nz-card>
    </div>
  `
})
export class ShipmentListComponent implements OnInit {
  private svc = inject(ShipmentService);
  private message = inject(NzMessageService);

  data = signal<Shipment[]>([]);
  loading = signal(false);
  searchText = signal('');
  activeOnly = signal(false);

  filteredData = computed(() => {
    let result = this.data();
    if (this.activeOnly()) {
      result = result.filter(x => x.status !== ShipmentStatus.Delivered);
    }
    const search = this.searchText().toLowerCase();
    if (search) result = result.filter(x =>
      String(x.id).includes(search) ||
      (x.trackingNumber ?? '').toLowerCase().includes(search) ||
      (x.orderNumber ?? '').toLowerCase().includes(search)
    );
    return result;
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load shipments'); this.loading.set(false); }
    });
  }

  getStatusColor(status: ShipmentStatus): string {
    const map: Record<string, string> = {
      Preparing: 'processing', Shipped: 'cyan', InTransit: 'orange', Delivered: 'success'
    };
    return map[status] ?? 'default';
  }
}
