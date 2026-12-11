import { Payload } from '../models/payload.model';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ProductionOrder } from '../models/production.model';

@Injectable({ providedIn: 'root' })
export class ProductionOrderService {
  private apiUrl = `${environment.apiUrl}/productionorders`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ProductionOrder[]> { return this.http.get<any[]>(this.apiUrl).pipe(map(list => list.map(toOrder))); }
  getById(id: number): Observable<ProductionOrder> { return this.http.get<any>(`${this.apiUrl}/${id}`).pipe(map(toOrder)); }
  create(dto: Payload<ProductionOrder>): Observable<ProductionOrder> { return this.http.post<ProductionOrder>(this.apiUrl, dto); }
  update(id: number, dto: Payload<ProductionOrder>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  updateStatus(id: number, dto: { status: string }): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/status`, dto);
  }

  getByStatus(status: string): Observable<ProductionOrder[]> {
    return this.http.get<any[]>(`${this.apiUrl}/by-status/${status}`).pipe(map(list => list.map(toOrder)));
  }
}

/** Maps the API's ProductionOrderDto (startDate, dueDate, assignedEmployeeName) to the client model. */
function toOrder(d: any): ProductionOrder {
  return {
    ...d,
    orderNumber: d.orderNumber ?? `PO-${String(d.id).padStart(4, '0')}`,
    employeeName: d.employeeName ?? d.assignedEmployeeName,
    plannedStartDate: d.plannedStartDate ?? d.startDate,
    plannedEndDate: d.plannedEndDate ?? d.dueDate,
    actualStartDate: d.actualStartDate ?? d.startDate
  };
}
