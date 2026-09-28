import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzTimelineModule } from 'ng-zorro-antd/timeline';
import { NzMessageService } from 'ng-zorro-antd/message';
import { MaintenanceService } from '../../../core/services/maintenance.service';
import { MaintenanceRecord, MaintenanceSchedule } from '../../../core/models/maintenance.model';

@Component({
  selector: 'app-maintenance-list',
  standalone: true,
  imports: [
    CommonModule,
    NzTableModule, NzButtonModule, NzTagModule, NzIconModule,
    NzCardModule, NzTabsModule, NzTimelineModule
  ],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Service Bay</h1>
      </div>

      <nz-card>
        <nz-tabs>
          <nz-tab nzTitle="Upcoming Schedule">
            @if (loadingUpcoming()) {
              <div style="text-align:center;padding:40px;color:#6b7280;">Loading...</div>
            } @else if (upcoming().length === 0) {
              <div style="text-align:center;padding:40px;color:#6b7280;">No upcoming maintenance scheduled.</div>
            } @else {
              <nz-timeline style="padding:24px 0 0 8px;">
                @for (item of upcoming(); track item.id) {
                  <nz-timeline-item [nzColor]="getUrgencyColor(item)">
                    <div class="timeline-item">
                      <div class="timeline-main">
                        <div style="color:#e5e7eb;font-weight:600;">{{ item.machineName ?? 'Station #' + item.machineId }}</div>
                        <div style="color:#6b7280;font-size:12px;">{{ item.notes ?? 'Scheduled maintenance' }}</div>
                        <div style="color:#9ca3af;font-size:12px;margin-top:2px;">
                          Next service: {{ item.nextServiceDate | date:'mediumDate' }}
                        </div>
                      </div>
                      <div class="days-badge"
                        [style.background]="getDaysUntilBg(item)"
                        [style.color]="getUrgencyColor(item) === 'red' ? '#ff4d4f' : getUrgencyColor(item) === 'orange' ? '#fa8c16' : '#1890ff'">
                        {{ getDaysUntil(item.nextServiceDate) }}d
                      </div>
                    </div>
                  </nz-timeline-item>
                }
              </nz-timeline>
            }
          </nz-tab>

          <nz-tab nzTitle="Service History">
            <nz-table #table [nzData]="records()" [nzLoading]="loadingRecords()"
              nzSize="middle" [nzPageSize]="20" nzShowSizeChanger>
              <thead>
                <tr>
                  <th>Station</th>
                  <th>Description</th>
                  <th>Technician</th>
                  <th>Date</th>
                  <th nzAlign="right">Cost</th>
                </tr>
              </thead>
              <tbody>
                @for (row of table.data; track row.id) {
                  <tr>
                    <td style="color:#e5e7eb;font-weight:500;">{{ row.machineName ?? 'Station #' + row.machineId }}</td>
                    <td style="color:#9ca3af;">{{ row.description }}</td>
                    <td style="color:#9ca3af;">{{ row.performedByName ?? '—' }}</td>
                    <td style="color:#9ca3af;">{{ row.maintenanceDate | date:'mediumDate' }}</td>
                    <td nzAlign="right" style="color:#52c41a;">
                      {{ row.cost != null ? ('₾' + (row.cost | number:'1.2-2')) : '—' }}
                    </td>
                  </tr>
                }
              </tbody>
            </nz-table>
          </nz-tab>
        </nz-tabs>
      </nz-card>
    </div>
  `,
  styles: [`
    .timeline-item { display:flex; justify-content:space-between; align-items:flex-start; }
    .timeline-main { flex:1; }
    .days-badge { padding:3px 10px; border-radius:6px; font-size:12px; font-weight:700; margin-left:12px; flex-shrink:0; }
  `]
})
export class MaintenanceListComponent implements OnInit {
  private svc = inject(MaintenanceService);
  private message = inject(NzMessageService);

  upcoming = signal<MaintenanceSchedule[]>([]);
  records = signal<MaintenanceRecord[]>([]);
  loadingUpcoming = signal(false);
  loadingRecords = signal(false);

  ngOnInit(): void {
    this.loadingUpcoming.set(true);
    this.svc.getUpcoming().subscribe({
      next: d => { this.upcoming.set(d); this.loadingUpcoming.set(false); },
      error: () => { this.message.error('Failed to load schedule'); this.loadingUpcoming.set(false); }
    });
    // Load recent history for machine 0 (all) — adapt if API supports it
    this.loadingRecords.set(true);
    this.svc.getByMachine(0).subscribe({
      next: d => { this.records.set(d); this.loadingRecords.set(false); },
      error: () => { this.loadingRecords.set(false); }
    });
  }

  getDaysUntil(date: string): number {
    const diff = new Date(date).getTime() - Date.now();
    return Math.max(0, Math.ceil(diff / (1000 * 60 * 60 * 24)));
  }

  getUrgencyColor(item: MaintenanceSchedule): string {
    const d = this.getDaysUntil(item.nextServiceDate);
    return d < 3 ? 'red' : d < 7 ? 'orange' : 'blue';
  }

  getDaysUntilBg(item: MaintenanceSchedule): string {
    const d = this.getDaysUntil(item.nextServiceDate);
    return d < 3 ? 'rgba(255,77,79,0.15)' : d < 7 ? 'rgba(250,140,22,0.15)' : 'rgba(24,144,255,0.15)';
  }
}
