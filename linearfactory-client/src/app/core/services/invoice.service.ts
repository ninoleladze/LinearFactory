import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Invoice } from '../models/invoice.model';

@Injectable({ providedIn: 'root' })
export class InvoiceService {
  private apiUrl = `${environment.apiUrl}/invoices`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Invoice[]> { return this.http.get<Invoice[]>(this.apiUrl); }
  getById(id: number): Observable<Invoice> { return this.http.get<Invoice>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<Invoice>): Observable<Invoice> { return this.http.post<Invoice>(this.apiUrl, dto); }
  update(id: number, dto: Partial<Invoice>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  generate(dto: { salesOrderId: number; dueDate: string }): Observable<Invoice> {
    return this.http.post<Invoice>(`${this.apiUrl}/generate`, dto);
  }

  send(id: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/send`, {});
  }

  markAsPaid(id: number, dto: { amount: number; paymentDate: string; paymentMethod: string }): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/mark-paid`, dto);
  }

  cancel(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}/cancel`);
  }

  getByCustomer(customerId: number): Observable<Invoice[]> {
    return this.http.get<Invoice[]>(`${this.apiUrl}/by-customer/${customerId}`);
  }

  getOverdue(): Observable<Invoice[]> {
    return this.http.get<Invoice[]>(`${this.apiUrl}/overdue`);
  }
}
