import { Payload } from '../models/payload.model';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Warehouse } from '../models/inventory.model';
import { InventoryItem } from '../models/inventory.model';

@Injectable({ providedIn: 'root' })
export class WarehouseService {
  private apiUrl = `${environment.apiUrl}/warehouses`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Warehouse[]> { return this.http.get<Warehouse[]>(this.apiUrl); }
  getById(id: number): Observable<Warehouse> { return this.http.get<Warehouse>(`${this.apiUrl}/${id}`); }
  create(dto: Payload<Warehouse>): Observable<Warehouse> { return this.http.post<Warehouse>(this.apiUrl, dto); }
  update(id: number, dto: Payload<Warehouse>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  getInventory(id: number): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.apiUrl}/${id}/inventory`);
  }
}
