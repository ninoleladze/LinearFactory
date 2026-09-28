import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzMessageService } from 'ng-zorro-antd/message';
import { PaymentService } from '../../../core/services/payment.service';
import { InvoiceService } from '../../../core/services/invoice.service';
import { Payment, Invoice } from '../../../core/models/invoice.model';

@Component({
  selector: 'app-payment-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule, ReactiveFormsModule,
    NzTableModule, NzButtonModule, NzInputModule, NzInputNumberModule,
    NzTagModule, NzIconModule, NzCardModule, NzSelectModule,
    NzModalModule, NzFormModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Treasury — Payments</h1>
        <button nz-button nzType="primary" (click)="openModal()">
          <span nz-icon nzType="plus"></span> Record Payment
        </button>
      </div>

      <nz-card style="margin-bottom:16px;">
        <input nz-input placeholder="Search by invoice # or reference..."
          [ngModel]="searchText()"
          (ngModelChange)="searchText.set($event)"
          style="width:280px;">
      </nz-card>

      <nz-card>
        <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
          nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
          <thead>
            <tr>
              <th>Invoice #</th>
              <th nzAlign="right">Amount</th>
              <th nzAlign="center">Method</th>
              <th>Date</th>
              <th>Reference</th>
              <th nzAlign="center">Status</th>
            </tr>
          </thead>
          <tbody>
            @for (row of table.data; track row.id) {
              <tr>
                <td style="color:#1890ff;font-weight:600;font-family:monospace;">{{ row.invoiceNumber ?? '—' }}</td>
                <td nzAlign="right" style="color:#52c41a;font-weight:600;">₾{{ row.amount | number:'1.2-2' }}</td>
                <td nzAlign="center">
                  <nz-tag [nzColor]="getMethodColor(row.paymentMethod)">{{ row.paymentMethod }}</nz-tag>
                </td>
                <td style="color:#9ca3af;">{{ row.paymentDate | date:'mediumDate' }}</td>
                <td style="color:#6b7280;font-family:monospace;font-size:12px;">{{ row.notes ?? '—' }}</td>
                <td nzAlign="center">
                  <nz-tag [nzColor]="row.status === 'Completed' ? 'success' : 'default'">{{ row.status }}</nz-tag>
                </td>
              </tr>
            }
          </tbody>
        </nz-table>
      </nz-card>
    </div>

    <!-- Record Payment Modal -->
    <nz-modal
      [(nzVisible)]="modalVisible"
      nzTitle="Record Payment"
      [nzFooter]="modalFooter"
      (nzOnCancel)="closeModal()">
      <ng-container *nzModalContent>
        <form nz-form [formGroup]="paymentForm" nzLayout="vertical">
          <nz-form-item>
            <nz-form-label nzRequired>Invoice</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <nz-select formControlName="invoiceId" nzPlaceHolder="Select invoice" style="width:100%;">
                @for (inv of invoices(); track inv.id) {
                  <nz-option [nzValue]="inv.id" [nzLabel]="inv.invoiceNumber + ' — ₾' + inv.totalAmount"></nz-option>
                }
              </nz-select>
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label nzRequired>Amount (₾)</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <nz-input-number formControlName="amount" [nzMin]="0.01" [nzStep]="0.01"
                style="width:100%;"></nz-input-number>
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label nzRequired>Method</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <nz-select formControlName="paymentMethod" nzPlaceHolder="Select method">
                <nz-option nzValue="BankTransfer" nzLabel="Bank Transfer"></nz-option>
                <nz-option nzValue="Cash" nzLabel="Cash"></nz-option>
                <nz-option nzValue="Card" nzLabel="Card"></nz-option>
                <nz-option nzValue="Check" nzLabel="Check"></nz-option>
              </nz-select>
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label>Reference</nz-form-label>
            <nz-form-control>
              <input nz-input formControlName="notes" placeholder="Transaction reference...">
            </nz-form-control>
          </nz-form-item>
        </form>
      </ng-container>
      <ng-template #modalFooter>
        <button nz-button (click)="closeModal()">Cancel</button>
        <button nz-button nzType="primary" [nzLoading]="saving()" (click)="savePayment()">Record</button>
      </ng-template>
    </nz-modal>
  `
})
export class PaymentListComponent implements OnInit {
  private svc = inject(PaymentService);
  private invoiceSvc = inject(InvoiceService);
  private fb = inject(FormBuilder);
  private message = inject(NzMessageService);

  data = signal<Payment[]>([]);
  invoices = signal<Invoice[]>([]);
  loading = signal(false);
  saving = signal(false);
  searchText = signal('');
  modalVisible = false;

  filteredData = computed(() => {
    const search = this.searchText().toLowerCase();
    if (!search) return this.data();
    return this.data().filter(x =>
      (x.invoiceNumber ?? '').toLowerCase().includes(search) ||
      (x.notes ?? '').toLowerCase().includes(search)
    );
  });

  paymentForm = this.fb.group({
    invoiceId: [null as number | null, Validators.required],
    amount: [0, [Validators.required, Validators.min(0.01)]],
    paymentMethod: ['BankTransfer', Validators.required],
    notes: ['']
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
    this.invoiceSvc.getAll().subscribe({ next: d => this.invoices.set(d), error: () => {} });
  }

  openModal(): void { this.paymentForm.reset({ paymentMethod: 'BankTransfer', amount: 0 }); this.modalVisible = true; }
  closeModal(): void { this.modalVisible = false; }

  savePayment(): void {
    if (this.paymentForm.invalid) {
      Object.values(this.paymentForm.controls).forEach(c => { c.markAsDirty(); c.updateValueAndValidity(); });
      return;
    }
    this.saving.set(true);
    const val = this.paymentForm.value;
    this.svc.create({
      invoiceId: val.invoiceId!,
      amount: val.amount!,
      paymentMethod: val.paymentMethod!,
      notes: val.notes ?? '',
      paymentDate: new Date().toISOString(),
      status: 'Completed'
    }).subscribe({
      next: p => {
        this.data.update(d => [p, ...d]);
        this.message.success('Payment recorded');
        this.closeModal();
        this.saving.set(false);

      },
      error: () => { this.message.error('Failed to record payment'); this.saving.set(false); }
    });
  }

  getMethodColor(method: string): string {
    const map: Record<string, string> = {
      BankTransfer: 'blue', Cash: 'green', Card: 'processing', Check: 'orange'
    };
    return map[method] ?? 'default';
  }
}
