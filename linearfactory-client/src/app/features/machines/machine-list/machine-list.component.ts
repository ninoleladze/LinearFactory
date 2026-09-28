import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzMessageService } from 'ng-zorro-antd/message';
import { MachineService } from '../../../core/services/machine.service';
import { Machine, MachineStatus } from '../../../core/models/machine.model';

@Component({
  selector: 'app-machine-list',
  standalone: true,
  imports: [
    CommonModule, RouterLink, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule, NzSelectModule,
    NzTagModule, NzIconModule, NzPopconfirmModule, NzCardModule, NzBadgeModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Factory Floor Stations</h1>
        <button nz-button nzType="primary" routerLink="./new">
          <span nz-icon nzType="plus"></span> Add Station
        </button>
      </div>

      <div style="display:flex;gap:12px;margin-bottom:16px;flex-wrap:wrap;">
        @for (badge of statusBadges(); track badge.label) {
          <div class="status-summary-badge" [style.borderColor]="badge.color" [style.color]="badge.color">
            <span class="badge-dot" [style.background]="badge.color"></span>
            {{ badge.label }}: <strong>{{ badge.count }}</strong>
          </div>
        }
      </div>

      <nz-card style="margin-bottom:16px;">
        <div style="display:flex;gap:12px;flex-wrap:wrap;align-items:center;">
          <input nz-input placeholder="Search by name or serial..."
            [ngModel]="searchText()"
            (ngModelChange)="searchText.set($event)"
            style="width:280px;">
          <nz-select
            [ngModel]="statusFilter()"
            (ngModelChange)="statusFilter.set($event)"
            nzPlaceHolder="All Statuses"
            nzAllowClear
            style="width:160px;">
            <nz-option nzValue="Running" nzLabel="Running"></nz-option>
            <nz-option nzValue="Idle" nzLabel="Idle"></nz-option>
            <nz-option nzValue="Maintenance" nzLabel="Maintenance"></nz-option>
            <nz-option nzValue="Offline" nzLabel="Offline"></nz-option>
          </nz-select>
        </div>
      </nz-card>

      <nz-card>
        <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
          nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
          <thead>
            <tr>
              <th>Station Name</th>
              <th>Serial #</th>
              <th>Type</th>
              <th>Production Line</th>
              <th nzAlign="center">Status</th>
              <th>Purchase Date</th>
              <th nzAlign="center">Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (row of table.data; track row.id) {
              <tr>
                <td style="color:#e5e7eb;font-weight:600;">{{ row.name }}</td>
                <td style="color:#9ca3af;font-family:monospace;font-size:12px;">{{ row.serialNumber }}</td>
                <td style="color:#9ca3af;">{{ row.machineTypeName ?? '—' }}</td>
                <td style="color:#9ca3af;">{{ row.productionLineName ?? '—' }}</td>
                <td nzAlign="center">
                  <nz-tag [nzColor]="getStatusColor(row.status)">
                    {{ row.status }}
                  </nz-tag>
                </td>
                <td style="color:#9ca3af;">{{ row.purchaseDate ? (row.purchaseDate | date:'mediumDate') : '—' }}</td>
                <td nzAlign="center">
                  <button nz-button nzType="text" nzSize="small" [routerLink]="[row.id, 'edit']" style="color:#1890ff;">
                    <span nz-icon nzType="edit"></span>
                  </button>
                  <button nz-button nzType="text" nzSize="small" nzDanger
                    nz-popconfirm nzPopconfirmTitle="Delete this station?"
                    (nzOnConfirm)="delete(row.id)">
                    <span nz-icon nzType="delete"></span>
                  </button>
                </td>
              </tr>
            }
          </tbody>
        </nz-table>
      </nz-card>
    </div>
  `,
  styles: [`
    .status-summary-badge {
      display: inline-flex; align-items: center; gap: 6px;
      padding: 6px 14px; border-radius: 20px;
      border: 1px solid; font-size: 13px;
      background: rgba(255,255,255,0.03);
    }
    .badge-dot { width:8px; height:8px; border-radius:50%; }
  `]
})
export class MachineListComponent implements OnInit {
  private svc = inject(MachineService);
  private message = inject(NzMessageService);

  data = signal<Machine[]>([]);
  loading = signal(false);
  searchText = signal('');
  statusFilter = signal<string | null>(null);

  filteredData = computed(() => {
    let result = this.data();
    const search = this.searchText().toLowerCase();
    const status = this.statusFilter();
    if (search) result = result.filter(x => x.name.toLowerCase().includes(search) || x.serialNumber.toLowerCase().includes(search));
    if (status) result = result.filter(x => x.status === status);
    return result;
  });

  statusBadges = computed(() => {
    const d = this.data();
    return [
      { label: 'Running', count: d.filter(x => x.status === MachineStatus.Running).length, color: '#52c41a' },
      { label: 'Idle', count: d.filter(x => x.status === MachineStatus.Idle).length, color: '#faad14' },
      { label: 'Maintenance', count: d.filter(x => x.status === MachineStatus.Maintenance).length, color: '#1890ff' },
      { label: 'Offline', count: d.filter(x => x.status === MachineStatus.Offline).length, color: '#ff4d4f' }
    ];
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load stations'); this.loading.set(false); }
    });
  }

  getStatusColor(status: string): string {
    const map: Record<string, string> = {
      Running: 'success', Idle: 'warning', Maintenance: 'processing', Offline: 'error'
    };
    return map[status] ?? 'default';
  }

  delete(id: number): void {
    this.svc.delete(id).subscribe({
      next: () => { this.data.update(d => d.filter(x => x.id !== id)); this.message.success('Station deleted'); },
      error: () => this.message.error('Delete failed')
    });
  }
}
