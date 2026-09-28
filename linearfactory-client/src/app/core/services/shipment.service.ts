import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Shipment } from '../models/shipment.model';

@Injectable({ providedIn: 'root' })
export class ShipmentService {
  private apiUrl = `${environment.apiUrl}/shipments`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Shipment[]> { return this.http.get<Shipment[]>(this.apiUrl); }
  getById(id: number): Observable<Shipment> { return this.http.get<Shipment>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<Shipment>): Observable<Shipment> { return this.http.post<Shipment>(this.apiUrl, dto); }
  update(id: number, dto: Partial<Shipment>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  updateStatus(id: number, dto: { status: string }): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/status`, dto);
  }

  markAsDelivered(id: number): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/deliver`, {});
  }

  getActive(): Observable<Shipment[]> {
    return this.http.get<Shipment[]>(`${this.apiUrl}/active`);
  }

  getByOrder(orderId: number): Observable<Shipment[]> {
    return this.http.get<Shipment[]>(`${this.apiUrl}/by-order/${orderId}`);
  }
}
