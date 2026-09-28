import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SupplierService } from '../../../core/services/supplier.service';
import { Supplier } from '../../../core/models/supplier.model';

@Component({
  selector: 'app-supplier-list',
  standalone: true,
  imports: [
    CommonModule, RouterLink, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule,
    NzTagModule, NzIconModule, NzPopconfirmModule, NzCardModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Vendor Network</h1>
        <button nz-button nzType="primary" routerLink="./new">
          <span nz-icon nzType="plus"></span> Add Vendor
        </button>
      </div>

      <nz-card style="margin-bottom:16px;">
        <input nz-input placeholder="Search vendors..."
          [ngModel]="searchText()"
          (ngModelChange)="searchText.set($event)"
          style="width:280px;">
      </nz-card>

      <nz-card>
        <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
          nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
          <thead>
            <tr>
              <th>Company</th>
              <th>Contact Person</th>
              <th>Email</th>
              <th>Phone</th>
              <th nzAlign="center">Status</th>
              <th nzAlign="center">Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (row of table.data; track row.id) {
              <tr>
                <td style="color:#e5e7eb;font-weight:600;">{{ row.name }}</td>
                <td style="color:#9ca3af;">{{ row.contactPerson ?? '—' }}</td>
                <td style="color:#1890ff;">{{ row.email ?? '—' }}</td>
                <td style="color:#9ca3af;">{{ row.phone ?? '—' }}</td>
                <td nzAlign="center">
                  <nz-tag [nzColor]="row.isActive ? 'success' : 'default'">
                    {{ row.isActive ? 'Active' : 'Inactive' }}
                  </nz-tag>
                </td>
                <td nzAlign="center">
                  <button nz-button nzType="text" nzSize="small" [routerLink]="[row.id, 'edit']" style="color:#1890ff;">
                    <span nz-icon nzType="edit"></span>
                  </button>
                  <button nz-button nzType="text" nzSize="small" nzDanger
                    nz-popconfirm nzPopconfirmTitle="Remove this vendor?"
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
  `
})
export class SupplierListComponent implements OnInit {
  private svc = inject(SupplierService);
  private message = inject(NzMessageService);

  data = signal<Supplier[]>([]);
  loading = signal(false);
  searchText = signal('');

  filteredData = computed(() => {
    const search = this.searchText().toLowerCase();
    if (!search) return this.data();
    return this.data().filter(x =>
      x.name.toLowerCase().includes(search) ||
      (x.contactPerson ?? '').toLowerCase().includes(search) ||
      (x.email ?? '').toLowerCase().includes(search)
    );
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load vendors'); this.loading.set(false); }
    });
  }

  delete(id: number): void {
    this.svc.delete(id).subscribe({
      next: () => { this.data.update(d => d.filter(x => x.id !== id)); this.message.success('Vendor removed'); },
      error: () => this.message.error('Delete failed')
    });
  }
}
