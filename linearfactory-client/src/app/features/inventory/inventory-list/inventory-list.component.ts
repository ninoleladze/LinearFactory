import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzProgressModule } from 'ng-zorro-antd/progress';
import { NzMessageService } from 'ng-zorro-antd/message';
import { InventoryService } from '../../../core/services/inventory.service';
import { InventoryItem } from '../../../core/models/inventory.model';

@Component({
  selector: 'app-inventory-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule,
    NzTagModule, NzIconModule, NzCardModule, NzProgressModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Parts Depot</h1>
      </div>

      <nz-card style="margin-bottom:16px;">
        <div style="display:flex;gap:12px;flex-wrap:wrap;align-items:center;">
          <input nz-input placeholder="Search by product or zone..."
            [ngModel]="searchText()"
            (ngModelChange)="searchText.set($event)"
            style="width:280px;">
          <span style="color:#9ca3af;font-size:13px;">
            {{ criticalCount() }} critical &bull; {{ lowCount() }} low stock
          </span>
        </div>
      </nz-card>

      <nz-card>
        <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
          nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
          <thead>
            <tr>
              <th>Product</th>
              <th>SKU / Zone</th>
              <th>Quantity</th>
              <th>Min Stock</th>
              <th nzAlign="center">Status</th>
            </tr>
          </thead>
          <tbody>
            @for (row of table.data; track row.id) {
              <tr [class.critical-row]="getItemStatus(row) === 'Critical'">
                <td style="color:#e5e7eb;font-weight:500;">{{ row.productName ?? '—' }}</td>
                <td style="color:#6b7280;font-size:12px;">{{ row.zoneName ?? '—' }} &bull; {{ row.warehouseName ?? '—' }}</td>
                <td>
                  <div style="min-width:120px;">
                    <div style="display:flex;justify-content:space-between;margin-bottom:4px;">
                      <span [style.color]="getItemStatus(row) === 'Critical' ? '#ff4d4f' : '#e5e7eb'">{{ row.quantity }}</span>
                      <span style="color:#6b7280;font-size:11px;">{{ row.unitOfMeasure }}</span>
                    </div>
                    <nz-progress
                      [nzPercent]="getPercent(row)"
                      [nzStrokeColor]="getProgressColor(row)"
                      nzSize="small"
                      [nzShowInfo]="false">
                    </nz-progress>
                  </div>
                </td>
                <td style="color:#6b7280;">{{ row.minimumStock }}</td>
                <td nzAlign="center">
                  <nz-tag [nzColor]="getStatusColor(row)">{{ getItemStatus(row) }}</nz-tag>
                </td>
              </tr>
            }
          </tbody>
        </nz-table>
      </nz-card>
    </div>
  `,
  styles: [`
    .critical-row td:first-child { border-left: 3px solid #ff4d4f !important; }
  `]
})
export class InventoryListComponent implements OnInit {
  private svc = inject(InventoryService);
  private message = inject(NzMessageService);

  data = signal<InventoryItem[]>([]);
  loading = signal(false);
  searchText = signal('');

  filteredData = computed(() => {
    const search = this.searchText().toLowerCase();
    if (!search) return this.data();
    return this.data().filter(x =>
      (x.productName ?? '').toLowerCase().includes(search) ||
      (x.zoneName ?? '').toLowerCase().includes(search)
    );
  });

  criticalCount = computed(() => this.data().filter(x => x.quantity < x.minimumStock).length);
  lowCount = computed(() => this.data().filter(x => x.quantity >= x.minimumStock && x.quantity < x.minimumStock * 2).length);

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load inventory'); this.loading.set(false); }
    });
  }

  getItemStatus(item: InventoryItem): string {
    if (item.quantity < item.minimumStock) return 'Critical';
    if (item.quantity < item.minimumStock * 2) return 'Low';
    return 'OK';
  }

  getStatusColor(item: InventoryItem): string {
    const s = this.getItemStatus(item);
    return s === 'Critical' ? 'error' : s === 'Low' ? 'warning' : 'success';
  }

  getPercent(item: InventoryItem): number {
    const max = item.maximumStock ?? item.minimumStock * 5;
    return Math.min(100, Math.round((item.quantity / max) * 100));
  }

  getProgressColor(item: InventoryItem): string {
    const s = this.getItemStatus(item);
    return s === 'Critical' ? '#ff4d4f' : s === 'Low' ? '#fa8c16' : '#52c41a';
  }
}
