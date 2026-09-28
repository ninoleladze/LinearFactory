import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SupplierService } from '../../../core/services/supplier.service';

@Component({
  selector: 'app-supplier-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule,
    NzSwitchModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>{{ isEdit() ? 'Edit Vendor' : 'Add Vendor' }}</h1>
        <button nz-button routerLink="/suppliers">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>
      <nz-card style="max-width:680px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">
            <nz-form-item>
              <nz-form-label nzRequired>Company Name</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <input nz-input formControlName="name" placeholder="Vendor company name">
              </nz-form-control>
            </nz-form-item>
            <nz-form-item>
              <nz-form-label>Contact Person</nz-form-label>
              <nz-form-control>
                <input nz-input formControlName="contactPerson" placeholder="Full name">
              </nz-form-control>
            </nz-form-item>
            <nz-form-item>
              <nz-form-label>Email</nz-form-label>
              <nz-form-control>
                <nz-input-group nzPrefixIcon="mail">
                  <input nz-input formControlName="email" type="email" placeholder="contact@vendor.com">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>
            <nz-form-item>
              <nz-form-label>Phone</nz-form-label>
              <nz-form-control>
                <nz-input-group nzPrefixIcon="phone">
                  <input nz-input formControlName="phone" placeholder="+995 ...">
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>
          </div>
          <nz-form-item>
            <nz-form-label>Address</nz-form-label>
            <nz-form-control>
              <textarea nz-input formControlName="address" [nzAutosize]="{ minRows:2, maxRows:3 }"
                placeholder="Vendor address..."></textarea>
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label>Active</nz-form-label>
            <nz-form-control>
              <nz-switch formControlName="isActive"></nz-switch>
            </nz-form-control>
          </nz-form-item>
          <div style="display:flex;gap:12px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : (isEdit() ? 'Update Vendor' : 'Add Vendor') }}
            </button>
            <button nz-button type="button" routerLink="/suppliers">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class SupplierFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(SupplierService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private message = inject(NzMessageService);

  isEdit = signal(false);
  loading = signal(false);

  form = this.fb.group({
    name: ['', Validators.required],
    contactPerson: [''],
    email: [''],
    phone: [''],
    address: [''],
    isActive: [true]
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.loading.set(true);
      this.svc.getById(+id).subscribe({
        next: s => { this.form.patchValue(s); this.loading.set(false); },
        error: () => { this.message.error('Failed to load vendor'); this.loading.set(false); }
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
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    const payload: any = this.form.value;
    if (id) {
      this.svc.update(+id, payload).subscribe({
        next: () => { this.message.success('Vendor updated'); this.router.navigate(['/suppliers']); },
        error: () => { this.message.error('Update failed'); this.loading.set(false); }
      });
    } else {
      this.svc.create(payload).subscribe({
        next: () => { this.message.success('Vendor added'); this.router.navigate(['/suppliers']); },
        error: () => { this.message.error('Create failed'); this.loading.set(false); }
      });
    }
  }
}
