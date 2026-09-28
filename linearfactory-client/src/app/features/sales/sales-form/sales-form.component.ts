import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzStepsModule } from 'ng-zorro-antd/steps';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { SalesOrderService } from '../../../core/services/sales-order.service';
import { CustomerService } from '../../../core/services/customer.service';
import { ProductService } from '../../../core/services/product.service';
import { Customer } from '../../../core/models/sales.model';
import { Product } from '../../../core/models/product.model';

interface OrderItem { productId: number; productName: string; quantity: number; unitPrice: number; }

@Component({
  selector: 'app-sales-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzInputNumberModule,
    NzSelectModule, NzDatePickerModule, NzButtonModule, NzIconModule,
    NzStepsModule, NzTableModule, NzDividerModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>New Sales Order</h1>
        <button nz-button routerLink="/sales">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>

      <nz-card style="max-width:820px;">
        <nz-steps [nzCurrent]="step()" nzSize="small" style="margin-bottom:24px;">
          <nz-step nzTitle="Dealer"></nz-step>
          <nz-step nzTitle="Line Items"></nz-step>
          <nz-step nzTitle="Review"></nz-step>
        </nz-steps>

        <!-- Step 0: Select customer -->
        @if (step() === 0) {
          <form nz-form [formGroup]="headerForm" nzLayout="vertical">
            <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">
              <nz-form-item style="grid-column:1/-1;">
                <nz-form-label nzRequired>Dealer / Customer</nz-form-label>
                <nz-form-control nzErrorTip="Required">
                  <nz-select formControlName="customerId" nzShowSearch nzPlaceHolder="Select dealer..."
                    style="width:100%;">
                    @for (c of customers(); track c.id) {
                      <nz-option [nzValue]="c.id" [nzLabel]="c.name + (c.taxNumber ? ' — ' + c.taxNumber : '')"></nz-option>
                    }
                  </nz-select>
                </nz-form-control>
              </nz-form-item>
              <nz-form-item>
                <nz-form-label nzRequired>Expected Delivery</nz-form-label>
                <nz-form-control nzErrorTip="Required">
                  <nz-date-picker formControlName="expectedDeliveryDate" style="width:100%;"></nz-date-picker>
                </nz-form-control>
              </nz-form-item>
              <nz-form-item>
                <nz-form-label>Order Notes</nz-form-label>
                <nz-form-control>
                  <textarea nz-input formControlName="notes" [nzAutosize]="{minRows:2,maxRows:4}"
                    placeholder="Special instructions..."></textarea>
                </nz-form-control>
              </nz-form-item>
            </div>
            <div style="margin-top:16px;">
              <button nz-button nzType="primary" (click)="nextStep()" [disabled]="headerForm.invalid">
                Next <span nz-icon nzType="arrow-right"></span>
              </button>
            </div>
          </form>
        }

        <!-- Step 1: Line items -->
        @if (step() === 1) {
          <div>
            <div style="display:grid;grid-template-columns:1fr auto auto auto;gap:8px;align-items:end;margin-bottom:16px;">
              <nz-select [(ngModel)]="newItemProductId" nzShowSearch nzPlaceHolder="Select part..."
                style="width:100%;">
                @for (p of products(); track p.id) {
                  <nz-option [nzValue]="p.id" [nzLabel]="p.name + ' — ' + p.sku"></nz-option>
                }
              </nz-select>
              <nz-input-number [(ngModel)]="newItemQty" [nzMin]="1" nzPlaceHolder="Qty" style="width:80px;"></nz-input-number>
              <nz-input-number [(ngModel)]="newItemPrice" [nzMin]="0" nzPlaceHolder="Price ₾" style="width:110px;"></nz-input-number>
              <button nz-button nzType="dashed" (click)="addItem()">
                <span nz-icon nzType="plus"></span> Add
              </button>
            </div>

            <nz-table [nzData]="items()" nzSize="small" [nzShowPagination]="false">
              <thead>
                <tr>
                  <th>Part</th>
                  <th nzAlign="right">Qty</th>
                  <th nzAlign="right">Unit Price</th>
                  <th nzAlign="right">Total</th>
                  <th nzAlign="center"></th>
                </tr>
              </thead>
              <tbody>
                @for (item of items(); track $index; let i = $index) {
                  <tr>
                    <td style="color:#e5e7eb;">{{ item.productName }}</td>
                    <td nzAlign="right" style="color:#9ca3af;">{{ item.quantity }}</td>
                    <td nzAlign="right" style="color:#9ca3af;">₾{{ item.unitPrice | number:'1.2-2' }}</td>
                    <td nzAlign="right" style="color:#13c2c2;">₾{{ (item.quantity * item.unitPrice) | number:'1.2-2' }}</td>
                    <td nzAlign="center">
                      <button nz-button nzType="text" nzSize="small" nzDanger (click)="removeItem(i)">
                        <span nz-icon nzType="delete"></span>
                      </button>
                    </td>
                  </tr>
                }
                @if (items().length === 0) {
                  <tr><td colspan="5" style="text-align:center;color:#6b7280;padding:16px;">No items added yet</td></tr>
                }
              </tbody>
            </nz-table>

            @if (items().length > 0) {
              <div style="text-align:right;margin-top:12px;font-size:16px;color:#13c2c2;font-weight:600;">
                Total: ₾{{ orderTotal() | number:'1.2-2' }}
              </div>
            }

            <div style="display:flex;gap:12px;margin-top:16px;">
              <button nz-button (click)="step.set(0)">
                <span nz-icon nzType="arrow-left"></span> Back
              </button>
              <button nz-button nzType="primary" (click)="nextStep()" [disabled]="items().length === 0">
                Review <span nz-icon nzType="arrow-right"></span>
              </button>
            </div>
          </div>
        }

        <!-- Step 2: Review & submit -->
        @if (step() === 2) {
          <div>
            <div style="display:grid;grid-template-columns:1fr 1fr;gap:8px 24px;margin-bottom:16px;">
              <div>
                <div style="color:#6b7280;font-size:12px;">Dealer</div>
                <div style="color:#e5e7eb;">{{ selectedCustomerName() }}</div>
              </div>
              <div>
                <div style="color:#6b7280;font-size:12px;">Expected Delivery</div>
                <div style="color:#e5e7eb;">{{ headerForm.value.expectedDeliveryDate | date:'mediumDate' }}</div>
              </div>
              @if (headerForm.value.notes) {
                <div style="grid-column:1/-1;">
                  <div style="color:#6b7280;font-size:12px;">Notes</div>
                  <div style="color:#9ca3af;">{{ headerForm.value.notes }}</div>
                </div>
              }
            </div>

            <nz-divider></nz-divider>

            <nz-table [nzData]="items()" nzSize="small" [nzShowPagination]="false">
              <thead>
                <tr>
                  <th>Part</th>
                  <th nzAlign="right">Qty</th>
                  <th nzAlign="right">Unit Price</th>
                  <th nzAlign="right">Total</th>
                </tr>
              </thead>
              <tbody>
                @for (item of items(); track $index) {
                  <tr>
                    <td style="color:#e5e7eb;">{{ item.productName }}</td>
                    <td nzAlign="right" style="color:#9ca3af;">{{ item.quantity }}</td>
                    <td nzAlign="right" style="color:#9ca3af;">₾{{ item.unitPrice | number:'1.2-2' }}</td>
                    <td nzAlign="right" style="color:#13c2c2;">₾{{ (item.quantity * item.unitPrice) | number:'1.2-2' }}</td>
                  </tr>
                }
              </tbody>
            </nz-table>
            <div style="text-align:right;margin-top:12px;font-size:18px;color:#13c2c2;font-weight:700;">
              Order Total: ₾{{ orderTotal() | number:'1.2-2' }}
            </div>

            <div style="display:flex;gap:12px;margin-top:20px;">
              <button nz-button (click)="step.set(1)">
                <span nz-icon nzType="arrow-left"></span> Back
              </button>
              <button nz-button nzType="primary" (click)="onSubmit()" [nzLoading]="loading()">
                {{ loading() ? 'Placing...' : 'Place Order' }}
              </button>
            </div>
          </div>
        }
      </nz-card>
    </div>
  `
})
export class SalesFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(SalesOrderService);
  private customerSvc = inject(CustomerService);
  private productSvc = inject(ProductService);
  private router = inject(Router);
  private msg = inject(NzMessageService);

  step = signal(0);
  loading = signal(false);
  customers = signal<Customer[]>([]);
  products = signal<Product[]>([]);
  items = signal<OrderItem[]>([]);

  newItemProductId: number | null = null;
  newItemQty = 1;
  newItemPrice = 0;

  headerForm = this.fb.group({
    customerId: [null as number | null, Validators.required],
    expectedDeliveryDate: [null as Date | null, Validators.required],
    notes: ['']
  });

  orderTotal = computed(() => this.items().reduce((s, i) => s + i.quantity * i.unitPrice, 0));

  selectedCustomerName = computed(() => {
    const id = this.headerForm.value.customerId;
    return this.customers().find(c => c.id === id)?.name ?? '';
  });

  ngOnInit(): void {
    this.customerSvc.getAll().subscribe(c => this.customers.set(c));
    this.productSvc.getAll().subscribe(p => this.products.set(p));
  }

  nextStep(): void {
    if (this.step() === 0 && this.headerForm.invalid) { this.headerForm.markAllAsTouched(); return; }
    this.step.update(s => s + 1);
  }

  addItem(): void {
    if (!this.newItemProductId || this.newItemQty < 1) return;
    const p = this.products().find(x => x.id === this.newItemProductId);
    if (!p) return;
    this.items.update(list => [
      ...list,
      { productId: p.id, productName: p.name, quantity: this.newItemQty, unitPrice: this.newItemPrice }
    ]);
    this.newItemProductId = null;
    this.newItemQty = 1;
    this.newItemPrice = 0;
  }

  removeItem(index: number): void {
    this.items.update(list => list.filter((_, i) => i !== index));
  }

  onSubmit(): void {
    this.loading.set(true);
    const raw = this.headerForm.getRawValue();
    const dto = {
      customerId: raw.customerId,
      expectedDeliveryDate: raw.expectedDeliveryDate?.toISOString(),
      notes: raw.notes,
      totalAmount: this.orderTotal(),
      items: this.items().map(i => ({ productId: i.productId, quantity: i.quantity, unitPrice: i.unitPrice, totalPrice: i.quantity * i.unitPrice }))
    };
    this.svc.create(dto).subscribe({
      next: () => { this.msg.success('Order placed'); this.router.navigate(['/sales']); },
      error: () => { this.msg.error('Failed to place order'); this.loading.set(false); }
    });
  }
}
