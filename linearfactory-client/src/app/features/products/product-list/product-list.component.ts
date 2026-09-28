import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ProductService } from '../../../core/services/product.service';
import { Product, ProductCategory } from '../../../core/models/product.model';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [
    CommonModule, RouterLink, FormsModule,
    NzTableModule, NzButtonModule, NzInputModule, NzSelectModule,
    NzTagModule, NzIconModule, NzPopconfirmModule, NzCardModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Vehicle Parts Catalog</h1>
        <button nz-button nzType="primary" routerLink="./new">
          <span nz-icon nzType="plus"></span> Add Part
        </button>
      </div>

      <nz-card style="margin-bottom:16px;">
        <div style="display:flex;gap:12px;flex-wrap:wrap;align-items:center;">
          <input nz-input placeholder="Search by name or SKU..."
            [ngModel]="searchText()"
            (ngModelChange)="searchText.set($event)"
            style="width:280px;">
          <nz-select
            [ngModel]="selectedCategory()"
            (ngModelChange)="selectedCategory.set($event)"
            nzPlaceHolder="All Categories"
            nzAllowClear
            style="width:200px;">
            @for (cat of categories(); track cat.id) {
              <nz-option [nzValue]="cat.id" [nzLabel]="cat.name"></nz-option>
            }
          </nz-select>
          <nz-select
            [ngModel]="statusFilter()"
            (ngModelChange)="statusFilter.set($event)"
            nzPlaceHolder="All Status"
            nzAllowClear
            style="width:140px;">
            <nz-option nzValue="active" nzLabel="Active"></nz-option>
            <nz-option nzValue="inactive" nzLabel="Inactive"></nz-option>
          </nz-select>
        </div>
      </nz-card>

      <nz-card>
        <nz-table #table [nzData]="filteredData()" [nzLoading]="loading()"
          nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
          <thead>
            <tr>
              <th>SKU</th>
              <th>Part Name</th>
              <th>Category</th>
              <th nzAlign="right">Unit Cost</th>
              <th nzAlign="right">Selling Price</th>
              <th nzAlign="center">Lead Time</th>
              <th nzAlign="center">Status</th>
              <th nzAlign="center">Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (row of table.data; track row.id) {
              <tr>
                <td style="color:#1890ff;font-family:monospace;font-size:12px;">{{ row.sku }}</td>
                <td style="color:#e5e7eb;font-weight:500;">{{ row.name }}</td>
                <td style="color:#9ca3af;">{{ row.categoryName ?? '—' }}</td>
                <td nzAlign="right" style="color:#9ca3af;">₾{{ row.unitCost | number:'1.2-2' }}</td>
                <td nzAlign="right" style="color:#52c41a;font-weight:600;">₾{{ row.sellingPrice | number:'1.2-2' }}</td>
                <td nzAlign="center" style="color:#9ca3af;">{{ row.leadTimeDays }}d</td>
                <td nzAlign="center">
                  <nz-tag [nzColor]="row.isActive ? 'success' : 'default'">
                    {{ row.isActive ? 'Active' : 'Inactive' }}
                  </nz-tag>
                </td>
                <td nzAlign="center">
                  <button nz-button nzType="text" nzSize="small"
                    [routerLink]="[row.id, 'edit']" style="color:#1890ff;">
                    <span nz-icon nzType="edit"></span>
                  </button>
                  <button nz-button nzType="text" nzSize="small" nzDanger
                    nz-popconfirm nzPopconfirmTitle="Delete this part?"
                    (nzOnConfirm)="delete(row.id)">
                    <span nz-icon nzType="delete"></span>
                  </button>
                </td>
              </tr>
            }
          </tbody>
        </nz-table>
      </nz-card>
    </div>
  `
})
export class ProductListComponent implements OnInit {
  private svc = inject(ProductService);
  private message = inject(NzMessageService);

  data = signal<Product[]>([]);
  categories = signal<ProductCategory[]>([]);
  loading = signal(false);
  searchText = signal('');
  selectedCategory = signal<number | null>(null);
  statusFilter = signal<string | null>(null);

  filteredData = computed(() => {
    let result = this.data();
    const search = this.searchText().toLowerCase();
    const cat = this.selectedCategory();
    const status = this.statusFilter();
    if (search) result = result.filter(x => x.name.toLowerCase().includes(search) || x.sku.toLowerCase().includes(search));
    if (cat) result = result.filter(x => x.categoryId === cat);
    if (status === 'active') result = result.filter(x => x.isActive);
    if (status === 'inactive') result = result.filter(x => !x.isActive);
    return result;
  });

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getAll().subscribe({
      next: d => { this.data.set(d); this.loading.set(false); },
      error: () => { this.message.error('Failed to load parts'); this.loading.set(false); }
    });
    this.svc.getCategories().subscribe({ next: c => this.categories.set(c), error: () => {} });
  }

  delete(id: number): void {
    this.svc.delete(id).subscribe({
      next: () => {
        this.data.update(d => d.filter(x => x.id !== id));
        this.message.success('Part deleted');
      },
      error: () => this.message.error('Delete failed')
    });
  }
}
