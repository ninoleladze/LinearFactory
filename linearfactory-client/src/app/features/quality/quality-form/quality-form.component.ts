import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { QualityService } from '../../../core/services/quality.service';
import { ProductionOrderService } from '../../../core/services/production-order.service';
import { EmployeeService } from '../../../core/services/employee.service';
import { ProductionOrder } from '../../../core/models/production.model';
import { Employee } from '../../../core/models/employee.model';
import { InspectionResult } from '../../../core/models/quality.model';

@Component({
  selector: 'app-quality-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule,
    NzSelectModule, NzDatePickerModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Log QC Inspection</h1>
        <button nz-button routerLink="/quality">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>

      <nz-card style="max-width:640px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">

            <nz-form-item style="grid-column:1/-1;">
              <nz-form-label nzRequired>Assembly Order</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-select formControlName="productionOrderId" nzShowSearch nzPlaceHolder="Select order..."
                  style="width:100%;">
                  @for (o of orders(); track o.id) {
                    <nz-option [nzValue]="o.id" [nzLabel]="'#' + o.id + ' — ' + (o.productName ?? 'Order')"></nz-option>
                  }
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Inspection Date</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-date-picker formControlName="inspectionDate" style="width:100%;"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Inspector</nz-form-label>
              <nz-form-control>
                <nz-select formControlName="inspectedById" nzShowSearch nzPlaceHolder="Select inspector..."
                  style="width:100%;" [nzAllowClear]="true">
                  @for (e of employees(); track e.id) {
                    <nz-option [nzValue]="e.id" [nzLabel]="e.firstName + ' ' + e.lastName"></nz-option>
                  }
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Result</nz-form-label>
              <nz-form-control>
                <nz-select formControlName="result" nzPlaceHolder="Select result..." style="width:100%;" [nzAllowClear]="true">
                  <nz-option nzValue="Passed" nzLabel="Passed"></nz-option>
                  <nz-option nzValue="Failed" nzLabel="Failed"></nz-option>
                  <nz-option nzValue="NeedsReview" nzLabel="Needs Review"></nz-option>
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item style="grid-column:1/-1;">
              <nz-form-label>Notes</nz-form-label>
              <nz-form-control>
                <textarea nz-input formControlName="notes"
                  [nzAutosize]="{minRows:3,maxRows:5}"
                  placeholder="Inspection notes, defects found..."></textarea>
              </nz-form-control>
            </nz-form-item>

          </div>

          <div style="display:flex;gap:12px;margin-top:8px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : 'Log Inspection' }}
            </button>
            <button nz-button type="button" routerLink="/quality">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class QualityFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(QualityService);
  private orderSvc = inject(ProductionOrderService);
  private employeeSvc = inject(EmployeeService);
  private router = inject(Router);
  private msg = inject(NzMessageService);

  loading = signal(false);
  orders = signal<ProductionOrder[]>([]);
  employees = signal<Employee[]>([]);

  form = this.fb.group({
    productionOrderId: [null as number | null, Validators.required],
    inspectionDate: [null as Date | null, Validators.required],
    inspectedById: [null as number | null],
    result: [null as InspectionResult | null],
    notes: ['']
  });

  ngOnInit(): void {
    this.orderSvc.getAll().subscribe(o => this.orders.set(o));
    this.employeeSvc.getAll().subscribe(e => this.employees.set(e));
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading.set(true);
    const raw = this.form.getRawValue();
    const dto = { ...raw, inspectionDate: raw.inspectionDate?.toISOString() };
    this.svc.createInspection(dto).subscribe({
      next: () => { this.msg.success('Inspection logged'); this.router.navigate(['/quality']); },
      error: () => { this.msg.error('Save failed'); this.loading.set(false); }
    });
  }
}
