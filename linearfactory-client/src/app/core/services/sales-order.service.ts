import { Payload } from '../models/payload.model';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SalesOrder, SalesOrderItem, SalesReport, CreateSalesOrderRequest } from '../models/sales.model';

@Injectable({ providedIn: 'root' })
export class SalesOrderService {
  private apiUrl = `${environment.apiUrl}/salesorders`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<SalesOrder[]> { return this.http.get<SalesOrder[]>(this.apiUrl); }
  getById(id: number): Observable<SalesOrder> { return this.http.get<SalesOrder>(`${this.apiUrl}/${id}`); }
  create(dto: CreateSalesOrderRequest): Observable<SalesOrder> { return this.http.post<SalesOrder>(this.apiUrl, dto); }
  update(id: number, dto: Payload<SalesOrder>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  confirm(id: number): Observable<void> { return this.http.post<void>(`${this.apiUrl}/${id}/confirm`, {}); }

  addItem(id: number, dto: Payload<SalesOrderItem>): Observable<SalesOrderItem> {
    return this.http.post<SalesOrderItem>(`${this.apiUrl}/${id}/items`, dto);
  }

  removeItem(orderId: number, itemId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${orderId}/items/${itemId}`);
  }

  updateItemQty(orderId: number, itemId: number, qty: number): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${orderId}/items/${itemId}/quantity`, { quantity: qty });
  }

  getByCustomer(customerId: number): Observable<SalesOrder[]> {
    return this.http.get<SalesOrder[]>(`${this.apiUrl}/by-customer/${customerId}`);
  }

  getByStatus(status: string): Observable<SalesOrder[]> {
    return this.http.get<SalesOrder[]>(`${this.apiUrl}/by-status/${status}`);
  }

  getReport(period?: string): Observable<SalesReport> {
    const url = period ? `${this.apiUrl}/report?period=${period}` : `${this.apiUrl}/report`;
    return this.http.get<SalesReport>(url);
  }
}
