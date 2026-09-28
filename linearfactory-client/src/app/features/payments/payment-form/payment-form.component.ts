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
import { PaymentService } from '../../../core/services/payment.service';
import { InvoiceService } from '../../../core/services/invoice.service';
import { Invoice } from '../../../core/models/invoice.model';

@Component({
  selector: 'app-payment-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzInputNumberModule,
    NzSelectModule, NzDatePickerModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Record Payment</h1>
        <button nz-button routerLink="/payments">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>

      <nz-card style="max-width:560px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">

          <nz-form-item>
            <nz-form-label nzRequired>Invoice</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <nz-select formControlName="invoiceId" nzShowSearch nzPlaceHolder="Select invoice..."
                style="width:100%;">
                @for (inv of invoices(); track inv.id) {
                  <nz-option [nzValue]="inv.id"
                    [nzLabel]="inv.invoiceNumber + ' — ' + (inv.customerName ?? '') + ' (₾' + (inv.totalAmount - inv.paidAmount | number:'1.2-2') + ' due)'">
                  </nz-option>
                }
              </nz-select>
            </nz-form-control>
          </nz-form-item>

          <div style="display:grid;grid-template-columns:1fr 1fr;gap:0 16px;">
            <nz-form-item>
              <nz-form-label nzRequired>Amount (₾)</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-input-group nzPrefix="₾">
                  <nz-input-number formControlName="amount" [nzMin]="0.01" style="width:100%;"
                    nzPlaceHolder="0.00"></nz-input-number>
                </nz-input-group>
              </nz-form-control>
            </nz-form-item>

            <nz-form-item>
              <nz-form-label nzRequired>Payment Date</nz-form-label>
              <nz-form-control nzErrorTip="Required">
                <nz-date-picker formControlName="paymentDate" style="width:100%;"></nz-date-picker>
              </nz-form-control>
            </nz-form-item>
          </div>

          <nz-form-item>
            <nz-form-label nzRequired>Payment Method</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <nz-select formControlName="paymentMethod" nzPlaceHolder="Select method..." style="width:100%;">
                <nz-option nzValue="BankTransfer" nzLabel="Bank Transfer"></nz-option>
                <nz-option nzValue="Cash" nzLabel="Cash"></nz-option>
                <nz-option nzValue="Card" nzLabel="Card"></nz-option>
                <nz-option nzValue="Cheque" nzLabel="Cheque"></nz-option>
              </nz-select>
            </nz-form-control>
          </nz-form-item>

          <nz-form-item>
            <nz-form-label>Notes</nz-form-label>
            <nz-form-control>
              <textarea nz-input formControlName="notes"
                [nzAutosize]="{minRows:2,maxRows:4}"
                placeholder="Reference number, remarks..."></textarea>
            </nz-form-control>
          </nz-form-item>

          <div style="display:flex;gap:12px;margin-top:8px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : 'Record Payment' }}
            </button>
            <button nz-button type="button" routerLink="/payments">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class PaymentFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(PaymentService);
  private invoiceSvc = inject(InvoiceService);
  private router = inject(Router);
  private msg = inject(NzMessageService);

  loading = signal(false);
  invoices = signal<Invoice[]>([]);

  form = this.fb.group({
    invoiceId: [null as number | null, Validators.required],
    amount: [null as number | null, [Validators.required, Validators.min(0.01)]],
    paymentDate: [null as Date | null, Validators.required],
    paymentMethod: ['', Validators.required],
    notes: ['']
  });

  ngOnInit(): void {
    this.invoiceSvc.getAll().subscribe(inv =>
      this.invoices.set(inv.filter(i => i.status !== 'Paid' && i.status !== 'Cancelled'))
    );
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading.set(true);
    const raw = this.form.getRawValue();
    const dto = { ...raw, paymentDate: raw.paymentDate?.toISOString(), status: 'Completed' };
    this.svc.create(dto).subscribe({
      next: () => { this.msg.success('Payment recorded'); this.router.navigate(['/payments']); },
      error: () => { this.msg.error('Save failed'); this.loading.set(false); }
    });
  }
}
