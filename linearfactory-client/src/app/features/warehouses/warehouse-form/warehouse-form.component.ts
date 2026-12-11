import { Observable } from 'rxjs';
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { WarehouseService } from '../../../core/services/warehouse.service';

@Component({
  selector: 'app-warehouse-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule,
    NzInputNumberModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>{{ isEdit() ? 'Edit Depot' : 'Add Depot' }}</h1>
        <button nz-button routerLink="/warehouses">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>
      <nz-card style="max-width:560px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <nz-form-item>
            <nz-form-label nzRequired>Depot Name</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <input nz-input formControlName="name" placeholder="e.g. Main Parts Depot">
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label nzRequired>Location</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <nz-input-group nzPrefixIcon="environment">
                <input nz-input formControlName="location" placeholder="Building E - Ground Floor">
              </nz-input-group>
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label nzRequired>Total Capacity</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <nz-input-number formControlName="totalCapacity" [nzMin]="1" style="width:100%;"
                nzPlaceHolder="e.g. 50000"></nz-input-number>
            </nz-form-control>
          </nz-form-item>
          <div style="display:flex;gap:12px;margin-top:8px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : (isEdit() ? 'Update' : 'Create') }}
            </button>
            <button nz-button type="button" routerLink="/warehouses">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class WarehouseFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(WarehouseService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private msg = inject(NzMessageService);

  isEdit = signal(false);
  loading = signal(false);
  editId = signal<number | null>(null);

  form = this.fb.group({
    name: ['', Validators.required],
    location: ['', Validators.required],
    totalCapacity: [1000, [Validators.required, Validators.min(1)]]
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.editId.set(+id);
      this.svc.getById(+id).subscribe(d => this.form.patchValue(d));
    }
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading.set(true);
    const dto = this.form.getRawValue();
    const req: Observable<unknown> = this.isEdit() ? this.svc.update(this.editId()!, dto) : this.svc.create(dto);
    req.subscribe({
      next: () => { this.msg.success(this.isEdit() ? 'Updated' : 'Created'); this.router.navigate(['/warehouses']); },
      error: () => { this.msg.error('Save failed'); this.loading.set(false); }
    });
  }
}
