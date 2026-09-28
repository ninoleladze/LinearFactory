import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { MachineService } from '../../../core/services/machine.service';

@Component({
  selector: 'app-machine-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzSelectModule,
    NzDatePickerModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>{{ isEdit() ? 'Edit Station' : 'Add Station' }}</h1>
        <button nz-button routerLink="/machines">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>

      <nz-card style="max-width:720px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">
            <nz-form-item>
              <nz-form-label nzRequired>Station Name</nz-form-label>
              <nz-form-control nzErrorTip="Station name is required">
                <input nz-input formControlName="name" placeholder="e.g. CNC Station 4">
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Serial Number</nz-form-label>
              <nz-form-control nzErrorTip="Serial number is required">
                <input nz-input formControlName="serialNumber" placeholder="e.g. SN-20240001">
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Status</nz-form-label>
              <nz-form-control>
                <nz-select formControlName="status" nzPlaceHolder="Select status">
                  <nz-option nzValue="Idle" nzLabel="Idle"></nz-option>
                  <nz-option nzValue="Running" nzLabel="Running"></nz-option>
                  <nz-option nzValue="Maintenance" nzLabel="Maintenance"></nz-option>
                  <nz-option nzValue="Offline" nzLabel="Offline"></nz-option>
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Purchase Date</nz-form-label>
              <nz-form-control>
                <nz-date-picker formControlName="purchaseDate" style="width:100%;" nzFormat="yyyy-MM-dd"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label>Warranty Expiry</nz-form-label>
              <nz-form-control>
                <nz-date-picker formControlName="warrantyExpiry" style="width:100%;" nzFormat="yyyy-MM-dd"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>
          </div>

          <div style="display:flex;gap:12px;margin-top:8px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : (isEdit() ? 'Update Station' : 'Create Station') }}
            </button>
            <button nz-button type="button" routerLink="/machines">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class MachineFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(MachineService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private message = inject(NzMessageService);

  isEdit = signal(false);
  loading = signal(false);

  form = this.fb.group({
    name: ['', Validators.required],
    serialNumber: ['', Validators.required],
    status: ['Idle'],
    purchaseDate: [null as Date | null],
    warrantyExpiry: [null as Date | null]
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.loading.set(true);
      this.svc.getById(+id).subscribe({
        next: m => {
          this.form.patchValue({
            name: m.name,
            serialNumber: m.serialNumber,
            status: m.status,
            purchaseDate: m.purchaseDate ? new Date(m.purchaseDate) : null,
            warrantyExpiry: null
          });
          this.loading.set(false);
        },
        error: () => { this.message.error('Failed to load station'); this.loading.set(false); }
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
      purchaseDate: val.purchaseDate ? (val.purchaseDate as Date).toISOString().split('T')[0] : undefined
    };
    if (id) {
      this.svc.update(+id, payload).subscribe({
        next: () => { this.message.success('Station updated'); this.router.navigate(['/machines']); },
        error: () => { this.message.error('Update failed'); this.loading.set(false); }
      });
    } else {
      this.svc.create(payload).subscribe({
        next: () => { this.message.success('Station created'); this.router.navigate(['/machines']); },
        error: () => { this.message.error('Create failed'); this.loading.set(false); }
      });
    }
  }
}
