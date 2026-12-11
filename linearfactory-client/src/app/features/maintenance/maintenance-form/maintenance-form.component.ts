import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { MaintenanceService } from '../../../core/services/maintenance.service';
import { MachineService } from '../../../core/services/machine.service';
import { EmployeeService } from '../../../core/services/employee.service';
import { Machine } from '../../../core/models/machine.model';
import { Employee } from '../../../core/models/employee.model';

@Component({
  selector: 'app-maintenance-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzInputNumberModule,
    NzSelectModule, NzDatePickerModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Log Service Record</h1>
        <button nz-button routerLink="/maintenance">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>

      <nz-card style="max-width:680px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">

            <nz-form-item style="grid-column:1/-1;">
              <nz-form-label nzRequired>Machine / Station</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-select formControlName="machineId" nzShowSearch nzPlaceHolder="Select machine..."
                  style="width:100%;">
                  @for (m of machines(); track m.id) {
                    <nz-option [nzValue]="m.id" [nzLabel]="m.name + ' — ' + m.serialNumber"></nz-option>
                  }
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Service Date</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-date-picker formControlName="maintenanceDate" style="width:100%;"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Technician</nz-form-label>
              <nz-form-control>
                <nz-select formControlName="performedById" nzShowSearch nzPlaceHolder="Select technician..."
                  style="width:100%;" [nzAllowClear]="true">
                  @for (e of employees(); track e.id) {
                    <nz-option [nzValue]="e.id" [nzLabel]="e.firstName + ' ' + e.lastName"></nz-option>
                  }
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item style="grid-column:1/-1;">
              <nz-form-label nzRequired>Description</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <textarea nz-input formControlName="description"
                  [nzAutosize]="{minRows:3,maxRows:5}"
                  placeholder="Describe work performed..."></textarea>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Cost (₾)</nz-form-label>
              <nz-form-control>
                <nz-input-group nzPrefix="₾">
                  <nz-input-number formControlName="cost" [nzMin]="0" style="width:100%;"
                    nzPlaceHolder="0.00"></nz-input-number>
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Next Scheduled Service</nz-form-label>
              <nz-form-control>
                <nz-date-picker formControlName="nextScheduledDate" style="width:100%;"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>

          </div>

          <div style="display:flex;gap:12px;margin-top:8px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : 'Log Service' }}
            </button>
            <button nz-button type="button" routerLink="/maintenance">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class MaintenanceFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(MaintenanceService);
  private machineSvc = inject(MachineService);
  private employeeSvc = inject(EmployeeService);
  private router = inject(Router);
  private msg = inject(NzMessageService);

  loading = signal(false);
  machines = signal<Machine[]>([]);
  employees = signal<Employee[]>([]);

  form = this.fb.group({
    machineId: [null as number | null, Validators.required],
    maintenanceDate: [null as Date | null, Validators.required],
    performedById: [null as number | null],
    description: ['', Validators.required],
    cost: [null as number | null],
    nextScheduledDate: [null as Date | null]
  });

  ngOnInit(): void {
    this.machineSvc.getAll().subscribe(m => this.machines.set(m));
    this.employeeSvc.getAll().subscribe(e => this.employees.set(e));
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading.set(true);
    const raw = this.form.getRawValue();
    const dto = {
      ...raw,
      maintenanceDate: raw.maintenanceDate?.toISOString(),
      nextScheduledDate: raw.nextScheduledDate?.toISOString()
    };
    this.svc.createRecord(dto).subscribe({
      next: () => { this.msg.success('Service record logged'); this.router.navigate(['/maintenance']); },
      error: () => { this.msg.error('Save failed'); this.loading.set(false); }
    });
  }
}
