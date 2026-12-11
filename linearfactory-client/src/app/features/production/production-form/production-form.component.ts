import { Observable } from 'rxjs';
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ProductionOrderService } from '../../../core/services/production-order.service';
import { ProductService } from '../../../core/services/product.service';
import { EmployeeService } from '../../../core/services/employee.service';
import { Product } from '../../../core/models/product.model';
import { Employee } from '../../../core/models/employee.model';

@Component({
  selector: 'app-production-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzInputNumberModule,
    NzSelectModule, NzDatePickerModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>{{ isEdit() ? 'Edit Assembly Order' : 'New Assembly Order' }}</h1>
        <button nz-button routerLink="/production">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>

      <nz-card style="max-width:720px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">

            <nz-form-item style="grid-column:1/-1;">
              <nz-form-label nzRequired>Vehicle / Part</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-select formControlName="productId" nzShowSearch nzPlaceHolder="Select product..."
                  style="width:100%;">
                  @for (p of products(); track p.id) {
                    <nz-option [nzValue]="p.id" [nzLabel]="p.name + ' — ' + p.sku"></nz-option>
                  }
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Quantity</nz-form-label>
              <nz-form-control nzErrorTip="Min 1">
                <nz-input-number formControlName="quantity" [nzMin]="1" style="width:100%;"
                  nzPlaceHolder="e.g. 10"></nz-input-number>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Priority (1-5)</nz-form-label>
              <nz-form-control nzErrorTip="1 = low, 5 = urgent">
                <nz-input-number formControlName="priority" [nzMin]="1" [nzMax]="5" style="width:100%;"></nz-input-number>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Start Date</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-date-picker formControlName="plannedStartDate" style="width:100%;"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Due Date</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-date-picker formControlName="plannedEndDate" style="width:100%;"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item style="grid-column:1/-1;">
              <nz-form-label>Assigned Technician</nz-form-label>
              <nz-form-control>
                <nz-select formControlName="assignedEmployeeId" nzShowSearch nzPlaceHolder="Select technician..."
                  style="width:100%;" [nzAllowClear]="true">
                  @for (e of employees(); track e.id) {
                    <nz-option [nzValue]="e.id" [nzLabel]="e.firstName + ' ' + e.lastName + ' — ' + e.position"></nz-option>
                  }
                </nz-select>
              </nz-form-control>
            </nz-form-item>

          </div>

          <div style="display:flex;gap:12px;margin-top:8px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : (isEdit() ? 'Update Order' : 'Create Order') }}
            </button>
            <button nz-button type="button" routerLink="/production">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class ProductionFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(ProductionOrderService);
  private productSvc = inject(ProductService);
  private employeeSvc = inject(EmployeeService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private msg = inject(NzMessageService);

  isEdit = signal(false);
  loading = signal(false);
  editId = signal<number | null>(null);
  products = signal<Product[]>([]);
  employees = signal<Employee[]>([]);

  form = this.fb.group({
    productId: [null as number | null, Validators.required],
    quantity: [1, [Validators.required, Validators.min(1)]],
    priority: [3, [Validators.required, Validators.min(1), Validators.max(5)]],
    plannedStartDate: [null as Date | null, Validators.required],
    plannedEndDate: [null as Date | null, Validators.required],
    assignedEmployeeId: [null as number | null]
  });

  ngOnInit(): void {
    this.productSvc.getAll().subscribe(p => this.products.set(p));
    this.employeeSvc.getAll().subscribe(e => this.employees.set(e));

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.editId.set(+id);
      this.svc.getById(+id).subscribe(d => this.form.patchValue({
        ...d,
        plannedStartDate: d.plannedStartDate ? new Date(d.plannedStartDate) : null,
        plannedEndDate: d.plannedEndDate ? new Date(d.plannedEndDate) : null
      }));
    }
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading.set(true);
    const raw = this.form.getRawValue();
    const dto = {
      ...raw,
      plannedStartDate: raw.plannedStartDate?.toISOString(),
      plannedEndDate: raw.plannedEndDate?.toISOString()
    };
    const req: Observable<unknown> = this.isEdit() ? this.svc.update(this.editId()!, dto) : this.svc.create(dto);
    req.subscribe({
      next: () => { this.msg.success(this.isEdit() ? 'Updated' : 'Order created'); this.router.navigate(['/production']); },
      error: () => { this.msg.error('Save failed'); this.loading.set(false); }
    });
  }
}
