import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ChartData, ChartOptions } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzProgressModule } from 'ng-zorro-antd/progress';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';
import { NzTimelineModule } from 'ng-zorro-antd/timeline';
import { NzIconModule } from 'ng-zorro-antd/icon';

interface StatCard {
  label: string;
  value: string;
  change: string;
  positive: boolean;
  icon: string;
  color: string;
}

interface PipelineOrder {
  id: string;
  model: string;
  progress: number;
  status: string;
  color: string;
}

interface LowStockItem {
  product: string;
  qty: number;
  min: number;
  status: string;
}

interface RecentOrder {
  orderNum: string;
  dealer: string;
  amount: number;
  status: string;
}

interface MaintenanceEvent {
  machine: string;
  type: string;
  daysUntil: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    NzCardModule, NzTableModule, NzTagModule, NzBadgeModule,
    NzProgressModule, NzStatisticModule, NzTimelineModule, NzIconModule,
    BaseChartDirective
  ],
  template: `
    <div class="page-container">
      <!-- Page header -->
      <div class="page-header">
        <div style="display:flex;align-items:center;gap:12px;">
          <h1>Command Center</h1>
          <div class="live-indicator">
            <span class="pulse-dot"></span>
            <span>LIVE</span>
          </div>
        </div>
        <span style="color:#6b7280;font-size:13px;">Last updated: just now</span>
      </div>

      <!-- Stats row -->
      <div class="stats-grid" style="grid-template-columns:repeat(5,1fr);">
        @for (stat of stats; track stat.label) {
          <div class="stat-card" [style.borderLeft]="'3px solid ' + stat.color">
            <div style="display:flex;justify-content:space-between;align-items:flex-start;">
              <div>
                <div class="stat-value">{{ stat.value }}</div>
                <div class="stat-label">{{ stat.label }}</div>
              </div>
              <div class="stat-icon" [style.background]="stat.color + '22'" [style.color]="stat.color">
                <span nz-icon [nzType]="stat.icon"></span>
              </div>
            </div>
            <div class="stat-change" [class.positive]="stat.positive" [class.negative]="!stat.positive">
              <span nz-icon [nzType]="stat.positive ? 'arrow-up' : 'arrow-down'"></span>
              {{ stat.change }}
            </div>
          </div>
        }
      </div>

      <!-- Row 2: Pipeline + Station Chart -->
      <div class="dash-row">
        <nz-card nzTitle="Assembly Pipeline" class="dash-half" [nzExtra]="pipelineExtra">
          <ng-template #pipelineExtra>
            <a routerLink="/production" style="color:#1890ff;font-size:13px;">View All</a>
          </ng-template>
          <div class="pipeline-list">
            @for (order of pipeline; track order.id) {
              <div class="pipeline-item">
                <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:6px;">
                  <div>
                    <span style="color:#e5e7eb;font-weight:600;font-size:13px;">{{ order.model }}</span>
                    <span style="color:#6b7280;font-size:11px;margin-left:8px;">#{{ order.id }}</span>
                  </div>
                  <nz-tag [nzColor]="order.color">{{ order.status }}</nz-tag>
                </div>
                <nz-progress [nzPercent]="order.progress" [nzStrokeColor]="order.color"
                  nzSize="small" [nzShowInfo]="true"></nz-progress>
              </div>
            }
          </div>
        </nz-card>

        <nz-card nzTitle="Station Status" class="dash-half">
          <div style="height:280px;display:flex;align-items:center;justify-content:center;">
            <canvas baseChart
              [data]="doughnutData"
              [options]="doughnutOptions"
              type="doughnut"
              style="max-height:260px;">
            </canvas>
          </div>
        </nz-card>
      </div>

      <!-- Row 3: Revenue chart + Low stock -->
      <div class="dash-row">
        <nz-card nzTitle="Revenue vs Cost (30 Days)" class="dash-half">
          <div style="height:260px;">
            <canvas baseChart
              [data]="lineData"
              [options]="lineOptions"
              type="line"
              style="max-height:250px;">
            </canvas>
          </div>
        </nz-card>

        <nz-card nzTitle="Low Stock Alerts" class="dash-half">
          <nz-table [nzData]="lowStock" nzSize="small" [nzShowPagination]="false">
            <thead>
              <tr>
                <th>Part</th>
                <th>Qty</th>
                <th>Min</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              @for (item of lowStock; track item.product) {
                <tr>
                  <td style="color:#e5e7eb;">{{ item.product }}</td>
                  <td [style.color]="item.qty < item.min ? '#ff4d4f' : '#e5e7eb'">{{ item.qty }}</td>
                  <td style="color:#6b7280;">{{ item.min }}</td>
                  <td>
                    <nz-tag [nzColor]="item.status === 'Critical' ? 'error' : item.status === 'Low' ? 'warning' : 'success'">
                      {{ item.status }}
                    </nz-tag>
                  </td>
                </tr>
              }
            </tbody>
          </nz-table>
        </nz-card>
      </div>

      <!-- Row 4: Recent orders + Maintenance -->
      <div class="dash-row">
        <nz-card nzTitle="Recent Dealer Orders" class="dash-half" [nzExtra]="ordersExtra">
          <ng-template #ordersExtra>
            <a routerLink="/sales" style="color:#1890ff;font-size:13px;">View All</a>
          </ng-template>
          <nz-table [nzData]="recentOrders" nzSize="small" [nzShowPagination]="false">
            <thead>
              <tr>
                <th>Order #</th>
                <th>Dealer</th>
                <th>Amount</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              @for (order of recentOrders; track order.orderNum) {
                <tr>
                  <td style="color:#1890ff;font-weight:600;">{{ order.orderNum }}</td>
                  <td style="color:#e5e7eb;">{{ order.dealer }}</td>
                  <td style="color:#52c41a;">&#x20BE;{{ order.amount | number:'1.0-0' }}</td>
                  <td>
                    <nz-tag [nzColor]="getOrderColor(order.status)">{{ order.status }}</nz-tag>
                  </td>
                </tr>
              }
            </tbody>
          </nz-table>
        </nz-card>

        <nz-card nzTitle="Upcoming Maintenance" class="dash-half">
          <nz-timeline>
            @for (event of maintenanceEvents; track event.machine) {
              <nz-timeline-item [nzColor]="event.daysUntil < 3 ? 'red' : event.daysUntil < 7 ? 'orange' : 'blue'">
                <div style="display:flex;justify-content:space-between;align-items:center;">
                  <div>
                    <div style="color:#e5e7eb;font-weight:600;font-size:13px;">{{ event.machine }}</div>
                    <div style="color:#6b7280;font-size:12px;">{{ event.type }}</div>
                  </div>
                  <span class="days-badge"
                    [style.background]="event.daysUntil < 3 ? 'rgba(255,77,79,0.15)' : event.daysUntil < 7 ? 'rgba(250,140,22,0.15)' : 'rgba(24,144,255,0.15)'"
                    [style.color]="event.daysUntil < 3 ? '#ff4d4f' : event.daysUntil < 7 ? '#fa8c16' : '#1890ff'">
                    {{ event.daysUntil }}d
                  </span>
                </div>
              </nz-timeline-item>
            }
          </nz-timeline>
        </nz-card>
      </div>
    </div>
  `,
  styles: [`
    .live-indicator {
      display: flex; align-items: center; gap: 6px;
      background: rgba(82,196,26,0.12); border: 1px solid rgba(82,196,26,0.25);
      border-radius: 20px; padding: 4px 10px;
      color: #52c41a; font-size: 11px; font-weight: 700; letter-spacing: 1px;
    }
    .pulse-dot {
      width: 8px; height: 8px; border-radius: 50%;
      background: #52c41a;
      animation: pulse 1.5s infinite;
    }
    @keyframes pulse { 0%,100% { opacity:1; transform:scale(1); } 50% { opacity:0.5; transform:scale(1.3); } }

    .stat-icon { width:40px; height:40px; border-radius:10px; display:flex; align-items:center; justify-content:center; font-size:18px; }
    .stat-change { margin-top:8px; font-size:12px; display:flex; align-items:center; gap:4px; }
    .stat-change.positive { color:#52c41a; }
    .stat-change.negative { color:#ff4d4f; }

    .dash-row { display:grid; grid-template-columns:1fr 1fr; gap:16px; margin-bottom:16px; }
    .dash-half { min-width:0; }

    .pipeline-list { display:flex; flex-direction:column; gap:16px; }
    .pipeline-item { padding: 8px 0; border-bottom: 1px solid rgba(255,255,255,0.04); }
    .pipeline-item:last-child { border-bottom: none; }

    .days-badge { padding:3px 8px; border-radius:6px; font-size:12px; font-weight:700; }
  `]
})
export class DashboardComponent implements OnInit {
  stats: StatCard[] = [
    { label: 'Active Assembly Orders', value: '47', change: '+12% this week', positive: true, icon: 'build', color: '#1890ff' },
    { label: 'Stations Running', value: '18/24', change: '-2 from yesterday', positive: false, icon: 'cluster', color: '#52c41a' },
    { label: 'Parts In Stock', value: '12,840', change: '+340 received', positive: true, icon: 'database', color: '#13c2c2' },
    { label: 'Monthly Revenue', value: '₾284,500', change: '+8.3% vs last month', positive: true, icon: 'rise', color: '#fa8c16' },
    { label: 'Active Alerts', value: '3', change: '2 critical, 1 low', positive: false, icon: 'warning', color: '#ff4d4f' }
  ];

  pipeline: PipelineOrder[] = [
    { id: 'AO-2401', model: 'Engine Block Assembly — Sedan 2.0T', progress: 78, status: 'In Progress', color: '#1890ff' },
    { id: 'AO-2402', model: 'Transmission Unit — SUV 4x4', progress: 45, status: 'In Progress', color: '#fa8c16' },
    { id: 'AO-2403', model: 'Brake System Kit — Hatchback', progress: 92, status: 'Near Done', color: '#52c41a' },
    { id: 'AO-2404', model: 'Suspension Set — Truck Heavy', progress: 15, status: 'Started', color: '#13c2c2' }
  ];

  doughnutData: ChartData<'doughnut'> = {
    labels: ['Running', 'Idle', 'Maintenance', 'Offline'],
    datasets: [{
      data: [18, 3, 2, 1],
      backgroundColor: ['#52c41a', '#fa8c16', '#1890ff', '#ff4d4f'],
      borderWidth: 0,
      hoverOffset: 4
    }]
  };

  doughnutOptions: ChartOptions<'doughnut'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'right',
        labels: { color: '#9ca3af', font: { size: 12 }, padding: 16 }
      }
    },
    cutout: '60%'
  };

  lineData: ChartData<'line'> = {
    labels: ['Day 3','Day 6','Day 9','Day 12','Day 15','Day 18','Day 21','Day 24','Day 27','Day 30'],
    datasets: [
      {
        label: 'Revenue',
        data: [8400, 9200, 10100, 8900, 11200, 10400, 12100, 11500, 13200, 12800],
        borderColor: '#1890ff',
        backgroundColor: 'rgba(24,144,255,0.08)',
        fill: true,
        tension: 0.4,
        pointBackgroundColor: '#1890ff',
        pointRadius: 3
      },
      {
        label: 'Cost',
        data: [5200, 5800, 6100, 5600, 7100, 6500, 7200, 7000, 7800, 7500],
        borderColor: '#fa8c16',
        backgroundColor: 'rgba(250,140,22,0.05)',
        fill: true,
        tension: 0.4,
        pointBackgroundColor: '#fa8c16',
        pointRadius: 3
      }
    ]
  };

  lineOptions: ChartOptions<'line'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        labels: { color: '#9ca3af', font: { size: 12 } }
      }
    },
    scales: {
      x: { ticks: { color: '#6b7280', font: { size: 11 } }, grid: { color: 'rgba(255,255,255,0.04)' } },
      y: { ticks: { color: '#6b7280', font: { size: 11 } }, grid: { color: 'rgba(255,255,255,0.04)' } }
    }
  };

  lowStock: LowStockItem[] = [
    { product: 'Brake Pad Set', qty: 12, min: 50, status: 'Critical' },
    { product: 'Oil Filter — 2.0T', qty: 28, min: 30, status: 'Low' },
    { product: 'Spark Plug NGK', qty: 95, min: 100, status: 'Low' },
    { product: 'Timing Belt', qty: 4, min: 20, status: 'Critical' },
    { product: 'Air Filter Set', qty: 150, min: 80, status: 'OK' }
  ];

  recentOrders: RecentOrder[] = [
    { orderNum: 'DO-8801', dealer: 'AutoBid Tbilisi', amount: 24500, status: 'Confirmed' },
    { orderNum: 'DO-8802', dealer: 'MegaMotors Batumi', amount: 18700, status: 'Processing' },
    { orderNum: 'DO-8803', dealer: 'Speed Parts Kutaisi', amount: 9200, status: 'Shipped' },
    { orderNum: 'DO-8804', dealer: 'GreenDrive Rustavi', amount: 31000, status: 'Delivered' },
    { orderNum: 'DO-8805', dealer: 'AutoBid Tbilisi', amount: 15400, status: 'Draft' }
  ];

  maintenanceEvents: MaintenanceEvent[] = [
    { machine: 'CNC Station 4', type: 'Preventive Maintenance', daysUntil: 1 },
    { machine: 'Welding Robot W2', type: 'Calibration Check', daysUntil: 3 },
    { machine: 'Paint Line PL-01', type: 'Filter Replacement', daysUntil: 6 },
    { machine: 'Assembly Arm A7', type: 'Lubrication Service', daysUntil: 10 },
    { machine: 'Press Unit PR-3', type: 'Annual Inspection', daysUntil: 14 }
  ];

  ngOnInit(): void {}

  getOrderColor(status: string): string {
    const map: Record<string, string> = {
      Draft: 'default', Confirmed: 'processing', Processing: 'blue',
      Shipped: 'cyan', Delivered: 'success', Cancelled: 'error'
    };
    return map[status] ?? 'default';
  }
}
