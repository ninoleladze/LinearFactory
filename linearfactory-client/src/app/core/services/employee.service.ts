import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Employee, EmployeeCertification } from '../models/employee.model';

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private apiUrl = `${environment.apiUrl}/employees`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Employee[]> { return this.http.get<Employee[]>(this.apiUrl); }
  getById(id: number): Observable<Employee> { return this.http.get<Employee>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<Employee>): Observable<Employee> { return this.http.post<Employee>(this.apiUrl, dto); }
  update(id: number, dto: Partial<Employee>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  getCertifications(id: number): Observable<EmployeeCertification[]> {
    return this.http.get<EmployeeCertification[]>(`${this.apiUrl}/${id}/certifications`);
  }

  assignCertification(id: number, dto: Partial<EmployeeCertification>): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/assign-certification`, dto);
  }

  getByDepartment(deptId: number): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${this.apiUrl}/by-department/${deptId}`);
  }
}
