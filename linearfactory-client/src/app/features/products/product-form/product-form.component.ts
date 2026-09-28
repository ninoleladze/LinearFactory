import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ProductService } from '../../../core/services/product.service';
import { ProductCategory } from '../../../core/models/product.model';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzInputNumberModule,
    NzSelectModule, NzSwitchModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>{{ isEdit() ? 'Edit Vehicle Part' : 'Add Vehicle Part' }}</h1>
        <button nz-button routerLink="/products">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>

      <nz-card style="max-width:720px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">
            <nz-form-item>
              <nz-form-label nzRequired>Part Name</nz-form-label>
              <nz-form-control nzErrorTip="Part name is required">
                <input nz-input formControlName="name" placeholder="e.g. Brake Pad Set — Sedan">
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>SKU</nz-form-label>
              <nz-form-control nzErrorTip="SKU is required">
                <nz-input-group [nzSuffix]="genBtn">
                  <input nz-input formControlName="sku" placeholder="PT-XXXXX">
                </nz-input-group>
                <ng-template #genBtn>
                  <button nz-button nzType="link" nzSize="small" type="button" (click)="generateSku()">
                    Generate
                  </button>
                </ng-template>
              </nz-form-control>
            </nz-form-item>
          </div>

          <nz-form-item>
            <nz-form-label>Description</nz-form-label>
            <nz-form-control>
              <textarea nz-input formControlName="description" [nzAutosize]="{ minRows:3, maxRows:5 }"
                placeholder="Optional description..."></textarea>
            </nz-form-control>
          </nz-form-item>

          <div style="display:grid;grid-template-columns:1fr 1fr 1fr;gap:0 16px;">
            <nz-form-item>
              <nz-form-label>Category</nz-form-label>
              <nz-form-control>
                <nz-select formControlName="categoryId" nzPlaceHolder="Select category" nzAllowClear>
                  @for (cat of categories(); track cat.id) {
                    <nz-option [nzValue]="cat.id" [nzLabel]="cat.name"></nz-option>
                  }
                </nz-select>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Unit Cost (₾)</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-input-number formControlName="unitCost" [nzMin]="0" [nzStep]="0.01"
                  nzPlaceHolder="0.00" style="width:100%;"></nz-input-number>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Selling Price (₾)</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-input-number formControlName="sellingPrice" [nzMin]="0" [nzStep]="0.01"
                  nzPlaceHolder="0.00" style="width:100%;"></nz-input-number>
              </nz-form-control>
            </nz-form-item>
          </div>

          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;align-items:end;">
            <nz-form-item>
              <nz-form-label>Lead Time (Days)</nz-form-label>
              <nz-form-control>
                <nz-input-number formControlName="leadTimeDays" [nzMin]="0"
                  nzPlaceHolder="0" style="width:100%;"></nz-input-number>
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
              {{ loading() ? 'Saving...' : (isEdit() ? 'Update Part' : 'Create Part') }}
            </button>
            <button nz-button type="button" routerLink="/products">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class ProductFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(ProductService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private message = inject(NzMessageService);

  isEdit = signal(false);
  loading = signal(false);
  categories = signal<ProductCategory[]>([]);

  form = this.fb.group({
    name: ['', Validators.required],
    sku: ['', Validators.required],
    description: [''],
    categoryId: [null as number | null],
    unitCost: [0, Validators.required],
    sellingPrice: [0, Validators.required],
    leadTimeDays: [1],
    isActive: [true]
  });

  ngOnInit(): void {
    this.svc.getCategories().subscribe({ next: c => this.categories.set(c), error: () => {} });
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.loading.set(true);
      this.svc.getById(+id).subscribe({
        next: p => { this.form.patchValue({ ...p, categoryId: p.categoryId as number | null }); this.loading.set(false); },
        error: () => { this.message.error('Failed to load part'); this.loading.set(false); }
      });
    }
  }

  generateSku(): void {
    const rand = Math.random().toString(36).substring(2, 7).toUpperCase();
    this.form.patchValue({ sku: `PT-${rand}` });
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
        next: () => { this.message.success('Part updated'); this.router.navigate(['/products']); },
        error: () => { this.message.error('Update failed'); this.loading.set(false); }
      });
    } else {
      this.svc.create(payload).subscribe({
        next: () => { this.message.success('Part created'); this.router.navigate(['/products']); },
        error: () => { this.message.error('Create failed'); this.loading.set(false); }
      });
    }
  }
}
