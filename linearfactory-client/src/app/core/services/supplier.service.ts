import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Supplier, PurchaseOrder } from '../models/supplier.model';

@Injectable({ providedIn: 'root' })
export class SupplierService {
  private apiUrl = `${environment.apiUrl}/suppliers`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Supplier[]> { return this.http.get<Supplier[]>(this.apiUrl); }
  getById(id: number): Observable<Supplier> { return this.http.get<Supplier>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<Supplier>): Observable<Supplier> { return this.http.post<Supplier>(this.apiUrl, dto); }
  update(id: number, dto: Partial<Supplier>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  getPurchaseOrders(supplierId: number): Observable<PurchaseOrder[]> {
    return this.http.get<PurchaseOrder[]>(`${this.apiUrl}/${supplierId}/purchase-orders`);
  }

  createPurchaseOrder(supplierId: number, dto: Partial<PurchaseOrder>): Observable<PurchaseOrder> {
    return this.http.post<PurchaseOrder>(`${this.apiUrl}/${supplierId}/purchase-orders`, dto);
  }
}
