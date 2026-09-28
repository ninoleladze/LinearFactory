import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Machine, MachineTelemetry } from '../models/machine.model';

@Injectable({ providedIn: 'root' })
export class MachineService {
  private apiUrl = `${environment.apiUrl}/machines`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Machine[]> { return this.http.get<Machine[]>(this.apiUrl); }
  getById(id: number): Observable<Machine> { return this.http.get<Machine>(`${this.apiUrl}/${id}`); }
  create(dto: Partial<Machine>): Observable<Machine> { return this.http.post<Machine>(this.apiUrl, dto); }
  update(id: number, dto: Partial<Machine>): Observable<void> { return this.http.put<void>(`${this.apiUrl}/${id}`, dto); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.apiUrl}/${id}`); }

  updateStatus(id: number, status: string): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/status`, { status });
  }

  getTelemetry(id: number, from?: string, to?: string): Observable<MachineTelemetry[]> {
    let url = `${this.apiUrl}/${id}/telemetry`;
    const params: string[] = [];
    if (from) params.push(`from=${from}`);
    if (to) params.push(`to=${to}`);
    if (params.length) url += `?${params.join('&')}`;
    return this.http.get<MachineTelemetry[]>(url);
  }
}
