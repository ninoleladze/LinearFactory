import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';
import { InventoryAlert } from '../models/dashboard.model';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private dashboardHub!: HubConnection;
  private notificationHub!: HubConnection;

  constructor(private authService: AuthService) {}

  startConnections(): void {
    const token = this.authService.getAccessToken();
    if (!token) return;

    this.dashboardHub = new HubConnectionBuilder()
      .withUrl(`${environment.hubUrl}/dashboard`, { accessTokenFactory: () => token })
      .withAutomaticReconnect()
      .build();

    this.notificationHub = new HubConnectionBuilder()
      .withUrl(`${environment.hubUrl}/notifications`, { accessTokenFactory: () => token })
      .withAutomaticReconnect()
      .build();

    this.dashboardHub.start()
      .then(() => this.dashboardHub.invoke('SubscribeToDashboard'))
      .catch(console.error);

    this.notificationHub.start().catch(console.error);
  }

  onMachineStatusChanged(cb: (id: number, status: string) => void): void {
    this.dashboardHub?.on('MachineStatusChanged', cb);
  }

  onOrderStatusChanged(cb: (id: number, status: string) => void): void {
    this.dashboardHub?.on('OrderStatusChanged', cb);
  }

  onInventoryAlert(cb: (item: InventoryAlert) => void): void {
    this.dashboardHub?.on('InventoryAlert', cb);
  }

  onNotification(cb: (notification: { message: string; type: string; timestamp: string }) => void): void {
    this.notificationHub?.on('NewNotification', cb);
  }

  stopConnections(): void {
    this.dashboardHub?.stop();
    this.notificationHub?.stop();
  }
}
