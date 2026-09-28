import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Customer } from '../models/sales.model';
import { SalesOrder } from '../models/sales.model';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private apiUrl = `${environment.apiUrl}/customers`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Customer[]> { return this.http.get<Customer[]>(this.apiUrl); }
  getById(id: number): Observable<Customer> { return this.http.get<Customer>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<Customer>): Observable<Customer> { return this.http.post<Customer>(this.apiUrl, dto); }
  update(id: number, dto: Partial<Customer>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  getOrders(id: number): Observable<SalesOrder[]> {
    return this.http.get<SalesOrder[]>(`${this.apiUrl}/${id}/orders`);
  }
}
