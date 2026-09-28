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
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzMessageService } from 'ng-zorro-antd/message';
import { DepartmentService } from '../../../core/services/department.service';
import { Department } from '../../../core/models/employee.model';

@Component({
  selector: 'app-department-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule, RouterLink,
    NzTableModule, NzButtonModule, NzInputModule,
    NzIconModule, NzPopconfirmModule, NzCardModule, NzTagModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Departments</h1>
        <button nz-button nzType="primary" routerLink="/departments/new">
          <span nz-icon nzType="plus"></span> Add Department
        </button>
      </div>

      <nz-card>
        <div style="margin-bottom:16px;">
          <input nz-input placeholder="Search departments..."
            [(ngModel)]="search"
            style="width:260px;">
        </div>

        <nz-table [nzData]="filtered()" [nzLoading]="loading()" nzSize="middle" [nzPageSize]="20">
          <thead>
            <tr>
              <th>Department</th>
              <th>Manager</th>
              <th nzAlign="center">Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (d of filtered(); track d.id) {
              <tr>
                <td style="color:#e5e7eb;font-weight:600;">{{ d.name }}</td>
                <td style="color:#9ca3af;">{{ d.managerName ?? '—' }}</td>
                <td nzAlign="center">
                  <button nz-button nzType="text" nzSize="small" [routerLink]="['/departments', d.id, 'edit']">
                    <span nz-icon nzType="edit"></span>
                  </button>
                  <button nz-button nzType="text" nzSize="small" nzDanger
                    nz-popconfirm nzPopconfirmTitle="Delete this department?"
                    (nzOnConfirm)="delete(d.id)">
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
export class DepartmentListComponent implements OnInit {
  private svc = inject(DepartmentService);
  private msg = inject(NzMessageService);

  data = signal<Department[]>([]);
  loading = signal(false);
  search = '';

  filtered() {
    const s = this.search.toLowerCase();
    return s ? this.data().filter(d => d.name.toLowerCase().includes(s)) : this.data();
  }

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.msg.error('Failed to load departments'); this.loading.set(false); }
    });
  }

  delete(id: number): void {
    this.svc.delete(id).subscribe({
      next: () => { this.data.update(d => d.filter(x => x.id !== id)); this.msg.success('Deleted'); },
      error: () => this.msg.error('Delete failed')
    });
  }
}
