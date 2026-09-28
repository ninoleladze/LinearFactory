import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { InventoryItem } from '../models/inventory.model';

@Injectable({ providedIn: 'root' })
export class InventoryService {
  private apiUrl = `${environment.apiUrl}/inventory`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<InventoryItem[]> { return this.http.get<InventoryItem[]>(this.apiUrl); }
  getById(id: number): Observable<InventoryItem> { return this.http.get<InventoryItem>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<InventoryItem>): Observable<InventoryItem> { return this.http.post<InventoryItem>(this.apiUrl, dto); }
  update(id: number, dto: Partial<InventoryItem>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  adjustQuantity(dto: { inventoryItemId: number; quantity: number; notes?: string }): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/adjust`, dto);
  }

  transfer(dto: { fromItemId: number; toZoneId: number; quantity: number }): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/transfer`, dto);
  }

  getLowStock(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.apiUrl}/low-stock`);
  }

  getByWarehouse(warehouseId: number): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.apiUrl}/by-warehouse/${warehouseId}`);
  }
}
