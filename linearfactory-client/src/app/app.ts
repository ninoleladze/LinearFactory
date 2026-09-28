import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { AuthService } from './core/services/auth.service';
import { SignalRService } from './core/services/signalr.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule, RouterOutlet, RouterLink, RouterLinkActive,
    NzLayoutModule, NzMenuModule, NzIconModule, NzAvatarModule,
    NzDropDownModule, NzBadgeModule
  ],
  template: `
    <nz-layout style="min-height:100vh;">
      @if (isLoggedIn) {
        <!-- Fixed sidebar -->
        <nz-sider
          nzCollapsible
          [(nzCollapsed)]="isCollapsed"
          [nzTrigger]="null"
          [nzWidth]="260"
          [nzCollapsedWidth]="80"
          style="background:#0d1321; position:fixed; height:100vh; left:0; top:0; z-index:100; overflow-y:auto; overflow-x:hidden;">

          <!-- Logo -->
          <div class="sider-logo" [class.collapsed]="isCollapsed">
            <div class="logo-icon">
              <span nz-icon nzType="robot" nzTheme="outline" style="color:#fff;font-size:18px;"></span>
            </div>
            @if (!isCollapsed) {
              <div class="logo-text">
                <div class="logo-name">LinearFactory</div>
                <div class="logo-sub">MES Platform</div>
              </div>
            }
          </div>

          <!-- Nav -->
          <ul nz-menu nzTheme="dark" nzMode="inline" [nzInlineCollapsed]="isCollapsed"
            style="background:transparent;border:none;margin-top:8px;">

            <li nz-menu-item routerLink="/dashboard" routerLinkActive="ant-menu-item-selected">
              <span nz-icon nzType="dashboard"></span>
              <span>Dashboard</span>
            </li>

            <li nz-submenu nzTitle="Assembly" nzIcon="build">
              <ul>
                <li nz-menu-item routerLink="/products" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="shop"></span><span>Vehicle Parts</span>
                </li>
                <li nz-menu-item routerLink="/production" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="ordered-list"></span><span>Assembly Orders</span>
                </li>
              </ul>
            </li>

            <li nz-submenu nzTitle="Factory Floor" nzIcon="setting">
              <ul>
                <li nz-menu-item routerLink="/machines" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="cluster"></span><span>Stations</span>
                </li>
                <li nz-menu-item routerLink="/maintenance" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="tool"></span><span>Maintenance</span>
                </li>
              </ul>
            </li>

            <li nz-submenu nzTitle="Workforce" nzIcon="team">
              <ul>
                <li nz-menu-item routerLink="/employees" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="user"></span><span>Technicians</span>
                </li>
              </ul>
            </li>

            <li nz-submenu nzTitle="Supply Chain" nzIcon="apartment">
              <ul>
                <li nz-menu-item routerLink="/inventory" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="database"></span><span>Parts Depot</span>
                </li>
                <li nz-menu-item routerLink="/suppliers" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="car"></span><span>Vendors</span>
                </li>
              </ul>
            </li>

            <li nz-submenu nzTitle="Commerce" nzIcon="dollar">
              <ul>
                <li nz-menu-item routerLink="/customers" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="contacts"></span><span>Dealers</span>
                </li>
                <li nz-menu-item routerLink="/sales" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="file-text"></span><span>Orders</span>
                </li>
                <li nz-menu-item routerLink="/invoices" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="file-done"></span><span>Invoices</span>
                </li>
                <li nz-menu-item routerLink="/payments" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="credit-card"></span><span>Payments</span>
                </li>
                <li nz-menu-item routerLink="/shipments" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="rocket"></span><span>Dispatch</span>
                </li>
              </ul>
            </li>

            <li nz-submenu nzTitle="Quality" nzIcon="safety-certificate">
              <ul>
                <li nz-menu-item routerLink="/quality" routerLinkActive="ant-menu-item-selected">
                  <span nz-icon nzType="check-circle"></span><span>QC Checks</span>
                </li>
              </ul>
            </li>

          </ul>

          <!-- Collapse trigger -->
          <div class="collapse-btn" (click)="isCollapsed = !isCollapsed">
            <span nz-icon [nzType]="isCollapsed ? 'menu-unfold' : 'menu-fold'" style="color:#6b7280;font-size:16px;"></span>
          </div>
        </nz-sider>

        <!-- Main content -->
        <nz-layout [style.marginLeft]="isCollapsed ? '80px' : '260px'" style="transition:margin-left 0.2s ease;">
          <!-- Top toolbar -->
          <nz-header class="top-toolbar">
            <button class="hamburger" (click)="isCollapsed = !isCollapsed">
              <span nz-icon [nzType]="isCollapsed ? 'menu-unfold' : 'menu-fold'"></span>
            </button>
            <div class="toolbar-center">AutoLine Manufacturing</div>
            <div class="toolbar-right">
              <nz-badge [nzCount]="3" class="notif-bell">
                <span nz-icon nzType="bell" style="font-size:18px;color:#9ca3af;cursor:pointer;"></span>
              </nz-badge>
              <span nz-dropdown [nzDropdownMenu]="userMenu" style="cursor:pointer;display:flex;align-items:center;gap:8px;">
                <nz-avatar
                  [nzText]="(currentUser$ | async)?.fullName?.[0] || 'U'"
                  style="background:#1890ff;flex-shrink:0;">
                </nz-avatar>
                <span class="user-name">{{ (currentUser$ | async)?.fullName }}</span>
                <span nz-icon nzType="down" style="color:#9ca3af;font-size:10px;"></span>
              </span>
              <nz-dropdown-menu #userMenu="nzDropdownMenu">
                <ul nz-menu>
                  <li nz-menu-item (click)="logout()">
                    <span nz-icon nzType="logout"></span> Sign Out
                  </li>
                </ul>
              </nz-dropdown-menu>
            </div>
          </nz-header>

          <nz-content style="min-height:calc(100vh - 56px - 32px);">
            <router-outlet></router-outlet>
          </nz-content>

          <!-- Footer -->
          <nz-footer class="app-footer">
            &copy; 2026 AutoLine Manufacturing &middot; LinearFactory MES v1.0
          </nz-footer>
        </nz-layout>

      } @else {
        <router-outlet></router-outlet>
      }
    </nz-layout>
  `,
  styles: [`
    /* Sidebar styles */
    .sider-logo {
      display: flex; align-items: center; gap: 12px;
      padding: 16px 20px;
      border-bottom: 1px solid rgba(255,255,255,0.06);
      margin-bottom: 4px;
      min-height: 64px;
      transition: padding 0.2s;
    }
    .sider-logo.collapsed { justify-content: center; padding: 16px 0; }
    .logo-icon {
      width: 36px; height: 36px; flex-shrink: 0;
      background: linear-gradient(135deg,#1890ff,#096dd9);
      border-radius: 8px;
      display: flex; align-items: center; justify-content: center;
    }
    .logo-text { overflow: hidden; }
    .logo-name { color: #e5e7eb; font-weight: 700; font-size: 14px; line-height: 1.2; white-space: nowrap; }
    .logo-sub  { color: #6b7280; font-size: 11px; white-space: nowrap; }

    .collapse-btn {
      position: absolute; bottom: 16px; left: 0; right: 0;
      display: flex; justify-content: center; align-items: center;
      height: 40px; cursor: pointer;
      border-top: 1px solid rgba(255,255,255,0.04);
      transition: background 0.2s;
    }
    .collapse-btn:hover { background: rgba(255,255,255,0.04); }

    /* Toolbar */
    .top-toolbar {
      background: #111827 !important;
      border-bottom: 1px solid rgba(255,255,255,0.06);
      display: flex; align-items: center; justify-content: space-between;
      padding: 0 20px;
      position: sticky; top: 0; z-index: 99;
      height: 56px !important; line-height: 56px !important;
    }
    .hamburger {
      background: none; border: none; cursor: pointer;
      color: #9ca3af; font-size: 18px; padding: 4px 8px;
      border-radius: 6px; transition: background 0.2s;
    }
    .hamburger:hover { background: rgba(255,255,255,0.06); }
    .toolbar-center { color: #e5e7eb; font-weight: 600; font-size: 15px; }
    .toolbar-right { display: flex; align-items: center; gap: 20px; }
    .notif-bell { display: flex; align-items: center; }
    .user-name { color: #e5e7eb; font-size: 14px; }

    /* Footer */
    .app-footer {
      height: 32px !important; line-height: 32px !important; padding: 0 24px;
      background: #0d1321; border-top: 1px solid rgba(255,255,255,0.06);
      color: #4b5563; font-size: 12px; text-align: center;
    }

    /* Sidebar menu overrides */
    nz-sider ::ng-deep .ant-menu-dark .ant-menu-item { color:#9ca3af; margin:2px 8px; border-radius:8px; width:calc(100% - 16px); }
    nz-sider ::ng-deep .ant-menu-dark .ant-menu-item:hover { color:#e5e7eb; background:rgba(255,255,255,0.05) !important; }
    nz-sider ::ng-deep .ant-menu-dark .ant-menu-item-selected { color:#1890ff !important; background:rgba(24,144,255,0.12) !important; }
    nz-sider ::ng-deep .ant-menu-dark .ant-menu-submenu-title { color:#9ca3af; margin:2px 8px; border-radius:8px; width:calc(100% - 16px); }
    nz-sider ::ng-deep .ant-menu-dark .ant-menu-submenu-title:hover { color:#e5e7eb; background:rgba(255,255,255,0.05) !important; }
    nz-sider ::ng-deep .ant-menu-dark .ant-menu-sub { background:rgba(0,0,0,0.2) !important; }
  `]
})
export class App implements OnInit, OnDestroy {
  // isCollapsed is plain boolean for nz-sider two-way binding [(nzCollapsed)]
  isCollapsed = false;

  private authService = inject(AuthService);
  private signalRService = inject(SignalRService);

  currentUser$ = this.authService.currentUser$;

  ngOnInit(): void {
    if (this.authService.isLoggedIn()) this.signalRService.startConnections();
  }

  ngOnDestroy(): void { this.signalRService.stopConnections(); }

  get isLoggedIn(): boolean { return this.authService.isLoggedIn(); }

  logout(): void { this.authService.logout(); }
}
