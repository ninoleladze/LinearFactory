import { Payload } from '../models/payload.model';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Department } from '../models/employee.model';

@Injectable({ providedIn: 'root' })
export class DepartmentService {
  private apiUrl = `${environment.apiUrl}/departments`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Department[]> { return this.http.get<Department[]>(this.apiUrl); }
  getById(id: number): Observable<Department> { return this.http.get<Department>(`${this.apiUrl}/${id}`); }
  create(dto: Payload<Department>): Observable<Department> { return this.http.post<Department>(this.apiUrl, dto); }
  update(id: number, dto: Payload<Department>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }
}
