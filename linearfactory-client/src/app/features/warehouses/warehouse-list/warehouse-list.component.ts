import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzMessageService } from 'ng-zorro-antd/message';
import { WarehouseService } from '../../../core/services/warehouse.service';
import { Warehouse } from '../../../core/models/inventory.model';

@Component({
  selector: 'app-warehouse-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule, RouterLink,
    NzTableModule, NzButtonModule, NzInputModule,
    NzIconModule, NzPopconfirmModule, NzCardModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Parts Depots</h1>
        <button nz-button nzType="primary" routerLink="/warehouses/new">
          <span nz-icon nzType="plus"></span> Add Depot
        </button>
      </div>

      <nz-card>
        <div style="margin-bottom:16px;">
          <input nz-input placeholder="Search depots..." [(ngModel)]="search" style="width:260px;">
        </div>
        <nz-table [nzData]="filtered()" [nzLoading]="loading()" nzSize="middle">
          <thead>
            <tr>
              <th>Depot Name</th>
              <th>Location</th>
              <th nzAlign="right">Capacity</th>
              <th>Manager</th>
              <th nzAlign="center">Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (w of filtered(); track w.id) {
              <tr>
                <td style="color:#e5e7eb;font-weight:600;">{{ w.name }}</td>
                <td style="color:#9ca3af;">{{ w.location }}</td>
                <td nzAlign="right" style="color:#13c2c2;">{{ w.totalCapacity | number }}</td>
                <td style="color:#9ca3af;">{{ w.managerName ?? '—' }}</td>
                <td nzAlign="center">
                  <button nz-button nzType="text" nzSize="small" [routerLink]="['/warehouses', w.id, 'edit']">
                    <span nz-icon nzType="edit"></span>
                  </button>
                  <button nz-button nzType="text" nzSize="small" nzDanger
                    nz-popconfirm nzPopconfirmTitle="Delete this depot?"
                    (nzOnConfirm)="delete(w.id)">
                    <span nz-icon nzType="delete"></span>
                  </button>
                </td>
              </tr>
            }
          </tbody>
        </nz-table>
      </nz-card>
    </div>
  `
})
export class WarehouseListComponent implements OnInit {
  private svc = inject(WarehouseService);
  private msg = inject(NzMessageService);

  data = signal<Warehouse[]>([]);
  loading = signal(false);
  search = '';

  filtered() {
    const s = this.search.toLowerCase();
    return s ? this.data().filter(w => w.name.toLowerCase().includes(s)) : this.data();
  }

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.msg.error('Failed to load depots'); this.loading.set(false); }
    });
  }

  delete(id: number): void {
    this.svc.delete(id).subscribe({
      next: () => { this.data.update(d => d.filter(x => x.id !== id)); this.msg.success('Deleted'); },
      error: () => this.msg.error('Delete failed')
    });
  }
}
