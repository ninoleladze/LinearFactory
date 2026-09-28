import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { EmployeeService } from '../../../core/services/employee.service';
import { DepartmentService } from '../../../core/services/department.service';
import { Department } from '../../../core/models/employee.model';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzSelectModule,
    NzDatePickerModule, NzSwitchModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>{{ isEdit() ? 'Edit Technician' : 'Add Technician' }}</h1>
        <button nz-button routerLink="/employees">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>

      <nz-card style="max-width:720px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">
            <nz-form-item>
              <nz-form-label nzRequired>First Name</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <input nz-input formControlName="firstName" placeholder="First name">
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Last Name</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <input nz-input formControlName="lastName" placeholder="Last name">
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Email</nz-form-label>
              <nz-form-control nzErrorTip="Valid email required">
                <nz-input-group nzPrefixIcon="mail">
                  <input nz-input formControlName="email" type="email" placeholder="tech@autolinemfg.com">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Phone</nz-form-label>
              <nz-form-control>
                <nz-input-group nzPrefixIcon="phone">
                  <input nz-input formControlName="phone" placeholder="+995 555 000 000">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Position</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <input nz-input formControlName="position" placeholder="e.g. Senior Technician">
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Department</nz-form-label>
              <nz-form-control>
                <nz-select formControlName="departmentId" nzPlaceHolder="Select department" nzAllowClear>
                  @for (dept of departments(); track dept.id) {
                    <nz-option [nzValue]="dept.id" [nzLabel]="dept.name"></nz-option>
                  }
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Hire Date</nz-form-label>
              <nz-form-control>
                <nz-date-picker formControlName="hireDate" style="width:100%;" nzFormat="yyyy-MM-dd"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Active</nz-form-label>
              <nz-form-control>
                <nz-switch formControlName="isActive"></nz-switch>
              </nz-form-control>
            </nz-form-item>
          </div>

          <div style="display:flex;gap:12px;margin-top:8px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : (isEdit() ? 'Update Technician' : 'Add Technician') }}
            </button>
            <button nz-button type="button" routerLink="/employees">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class EmployeeFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(EmployeeService);
  private deptSvc = inject(DepartmentService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private message = inject(NzMessageService);

  isEdit = signal(false);
  loading = signal(false);
  departments = signal<Department[]>([]);

  form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phone: [''],
    position: ['', Validators.required],
    departmentId: [null as number | null],
    hireDate: [null as Date | null],
    isActive: [true]
  });

  ngOnInit(): void {
    this.deptSvc.getAll().subscribe({ next: d => this.departments.set(d), error: () => {} });
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.loading.set(true);
      this.svc.getById(+id).subscribe({
        next: e => {
          this.form.patchValue({
            ...e,
            departmentId: e.departmentId as number | null,
            hireDate: e.hireDate ? new Date(e.hireDate) : null
          });
          this.loading.set(false);
        },
        error: () => { this.message.error('Failed to load technician'); this.loading.set(false); }
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach(c => { c.markAsDirty(); c.updateValueAndValidity(); });
      return;
    }
    this.loading.set(true);
    const id = this.route.snapshot.paramMap.get('id');
    const val = this.form.value;
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    const payload: any = {
      ...val,
      hireDate: val.hireDate ? (val.hireDate as Date).toISOString().split('T')[0] : ''
    };
    if (id) {
      this.svc.update(+id, payload).subscribe({
        next: () => { this.message.success('Technician updated'); this.router.navigate(['/employees']); },
        error: () => { this.message.error('Update failed'); this.loading.set(false); }
      });
    } else {
      this.svc.create(payload).subscribe({
        next: () => { this.message.success('Technician added'); this.router.navigate(['/employees']); },
        error: () => { this.message.error('Create failed'); this.loading.set(false); }
      });
    }
  }
}
