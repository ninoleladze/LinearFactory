import { Observable } from 'rxjs';
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { DepartmentService } from '../../../core/services/department.service';

@Component({
  selector: 'app-department-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    NzCardModule, NzFormModule, NzInputModule, NzButtonModule, NzIconModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>{{ isEdit() ? 'Edit Department' : 'Add Department' }}</h1>
        <button nz-button routerLink="/departments">
          <span nz-icon nzType="arrow-left"></span> Back
        </button>
      </div>
      <nz-card style="max-width:560px;">
        <form nz-form [formGroup]="form" (ngSubmit)="onSubmit()" nzLayout="vertical">
          <nz-form-item>
            <nz-form-label nzRequired>Department Name</nz-form-label>
            <nz-form-control nzErrorTip="Required">
              <input nz-input formControlName="name" placeholder="e.g. Assembly Line">
            </nz-form-control>
          </nz-form-item>
          <nz-form-item>
            <nz-form-label>Description</nz-form-label>
            <nz-form-control>
              <textarea nz-input formControlName="description"
                [nzAutosize]="{minRows:2,maxRows:4}" placeholder="Department description..."></textarea>
            </nz-form-control>
          </nz-form-item>
          <div style="display:flex;gap:12px;margin-top:8px;">
            <button nz-button nzType="primary" type="submit" [nzLoading]="loading()">
              {{ loading() ? 'Saving...' : (isEdit() ? 'Update' : 'Create') }}
            </button>
            <button nz-button type="button" routerLink="/departments">Cancel</button>
          </div>
        </form>
      </nz-card>
    </div>
  `
})
export class DepartmentFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(DepartmentService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private msg = inject(NzMessageService);

  isEdit = signal(false);
  loading = signal(false);
  editId = signal<number | null>(null);

  form = this.fb.group({
    name: ['', Validators.required],
    description: ['']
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
    const req: Observable<unknown> = this.isEdit()
      ? this.svc.update(this.editId()!, dto)
      : this.svc.create(dto);
    req.subscribe({
      next: () => { this.msg.success(this.isEdit() ? 'Updated' : 'Created'); this.router.navigate(['/departments']); },
      error: () => { this.msg.error('Save failed'); this.loading.set(false); }
    });
  }
}
