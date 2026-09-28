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
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { EmployeeService } from '../../../core/services/employee.service';
import { Employee } from '../../../core/models/employee.model';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [
    CommonModule, RouterLink, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule,
    NzTagModule, NzIconModule, NzPopconfirmModule, NzCardModule, NzTabsModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Workforce — Technicians</h1>
        <button nz-button nzType="primary" routerLink="./new">
          <span nz-icon nzType="plus"></span> Add Technician
        </button>
      </div>

      <nz-card style="margin-bottom:16px;">
        <input nz-input placeholder="Search technicians..."
          [ngModel]="searchText()"
          (ngModelChange)="searchText.set($event)"
          style="width:280px;">
      </nz-card>

      <!-- Department tabs -->
      <nz-card>
        <nz-tabs [nzSelectedIndex]="selectedTabIndex()" (nzSelectedIndexChange)="selectedTabIndex.set($event)">
          <nz-tab nzTitle="All">
            <ng-container *ngTemplateOutlet="tableTemplate; context:{data: filteredByTab()}"></ng-container>
          </nz-tab>
          @for (dept of departments(); track dept) {
            <nz-tab [nzTitle]="dept">
              <ng-container *ngTemplateOutlet="tableTemplate; context:{data: filteredByTab()}"></ng-container>
            </nz-tab>
          }
        </nz-tabs>
      </nz-card>

      <ng-template #tableTemplate let-data="data">
        <nz-table #table [nzData]="data" [nzLoading]="loading()"
          nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
          <thead>
            <tr>
              <th>Technician</th>
              <th>Position</th>
              <th>Department</th>
              <th nzAlign="center">Status</th>
              <th>Hire Date</th>
              <th nzAlign="center">Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (row of table.data; track row.id) {
              <tr>
                <td>
                  <div style="display:flex;align-items:center;gap:10px;">
                    <div class="avatar-initials">{{ getInitials(row) }}</div>
                    <div>
                      <div style="color:#e5e7eb;font-weight:600;">{{ row.firstName }} {{ row.lastName }}</div>
                      <div style="color:#6b7280;font-size:12px;">{{ row.email }}</div>
                    </div>
                  </div>
                </td>
                <td style="color:#9ca3af;">{{ row.position }}</td>
                <td style="color:#9ca3af;">{{ row.departmentName ?? '—' }}</td>
                <td nzAlign="center">
                  <nz-tag [nzColor]="row.isActive ? 'success' : 'default'">
                    {{ row.isActive ? 'Active' : 'Inactive' }}
                  </nz-tag>
                </td>
                <td style="color:#9ca3af;">{{ row.hireDate | date:'mediumDate' }}</td>
                <td nzAlign="center">
                  <button nz-button nzType="text" nzSize="small" [routerLink]="[row.id, 'edit']" style="color:#1890ff;">
                    <span nz-icon nzType="edit"></span>
                  </button>
                  <button nz-button nzType="text" nzSize="small" nzDanger
                    nz-popconfirm nzPopconfirmTitle="Remove this technician?"
                    (nzOnConfirm)="delete(row.id)">
                    <span nz-icon nzType="delete"></span>
                  </button>
                </td>
              </tr>
            }
          </tbody>
        </nz-table>
      </ng-template>
    </div>
  `,
  styles: [`
    .avatar-initials {
      width: 36px; height: 36px; border-radius: 50%;
      background: linear-gradient(135deg,#1890ff,#096dd9);
      color: #fff; font-weight: 700; font-size: 14px;
      display: flex; align-items: center; justify-content: center;
      flex-shrink: 0;
    }
  `]
})
export class EmployeeListComponent implements OnInit {
  private svc = inject(EmployeeService);
  private message = inject(NzMessageService);

  data = signal<Employee[]>([]);
  loading = signal(false);
  searchText = signal('');
  selectedTabIndex = signal(0);

  departments = computed(() => {
    const all = this.data().map(e => e.departmentName ?? '').filter(Boolean);
    return [...new Set(all)];
  });

  filteredData = computed(() => {
    let result = this.data();
    const search = this.searchText().toLowerCase();
    if (search) result = result.filter(e =>
      `${e.firstName} ${e.lastName}`.toLowerCase().includes(search) ||
      e.email.toLowerCase().includes(search) ||
      e.position.toLowerCase().includes(search)
    );
    return result;
  });

  filteredByTab = computed(() => {
    const idx = this.selectedTabIndex();
    const depts = this.departments();
    if (idx === 0) return this.filteredData();
    const dept = depts[idx - 1];
    return this.filteredData().filter(e => e.departmentName === dept);
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load technicians'); this.loading.set(false); }
    });
  }

  getInitials(emp: Employee): string {
    return `${emp.firstName[0] ?? ''}${emp.lastName[0] ?? ''}`.toUpperCase();
  }

  delete(id: number): void {
    this.svc.delete(id).subscribe({
      next: () => { this.data.update(d => d.filter(x => x.id !== id)); this.message.success('Technician removed'); },
      error: () => this.message.error('Delete failed')
    });
  }
}
