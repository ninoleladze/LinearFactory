import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ProductionOverview,
  MachineStatusSummary,
  InventoryAlert,
  SalesSummary,
  RevenueReport
} from '../models/dashboard.model';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private apiUrl = `${environment.apiUrl}/dashboard`;

  constructor(private http: HttpClient) {}

  getProductionOverview(): Observable<ProductionOverview> {
    return this.http.get<ProductionOverview>(`${this.apiUrl}/production`);
  }

  getMachineStatus(): Observable<MachineStatusSummary> {
    return this.http.get<MachineStatusSummary>(`${this.apiUrl}/machines`);
  }

  getInventoryAlerts(): Observable<InventoryAlert[]> {
    return this.http.get<InventoryAlert[]>(`${this.apiUrl}/inventory-alerts`);
  }

  getSalesSummary(): Observable<SalesSummary> {
    return this.http.get<SalesSummary>(`${this.apiUrl}/sales`);
  }

  getRevenueReport(period?: string): Observable<RevenueReport[]> {
    const url = period ? `${this.apiUrl}/revenue?period=${period}` : `${this.apiUrl}/revenue`;
    return this.http.get<RevenueReport[]>(url);
  }
}
