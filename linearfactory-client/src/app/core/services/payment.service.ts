import { Payload } from '../models/payload.model';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Payment } from '../models/invoice.model';

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private apiUrl = `${environment.apiUrl}/payments`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Payment[]> { return this.http.get<Payment[]>(this.apiUrl); }
  getById(id: number): Observable<Payment> { return this.http.get<Payment>(`${this.apiUrl}/${id}`); }
  create(dto: Payload<Payment>): Observable<Payment> { return this.http.post<Payment>(this.apiUrl, dto); }
  update(id: number, dto: Payload<Payment>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  refund(dto: { paymentId: number; amount: number; reason?: string }): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/refund`, dto);
  }

  getByInvoice(invoiceId: number): Observable<Payment[]> {
    return this.http.get<Payment[]>(`${this.apiUrl}/by-invoice/${invoiceId}`);
  }

  getHistory(from?: string, to?: string): Observable<Payment[]> {
    const params: string[] = [];
    if (from) params.push(`from=${from}`);
    if (to) params.push(`to=${to}`);
    const url = params.length ? `${this.apiUrl}/history?${params.join('&')}` : `${this.apiUrl}/history`;
    return this.http.get<Payment[]>(url);
  }
}
