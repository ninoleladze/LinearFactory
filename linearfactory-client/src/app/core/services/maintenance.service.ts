import { Payload } from '../models/payload.model';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MaintenanceRecord, MaintenanceSchedule } from '../models/maintenance.model';

@Injectable({ providedIn: 'root' })
export class MaintenanceService {
  private apiUrl = `${environment.apiUrl}/maintenance`;

  constructor(private http: HttpClient) {}

  createRecord(dto: Payload<MaintenanceRecord>): Observable<MaintenanceRecord> {
    return this.http.post<MaintenanceRecord>(this.apiUrl, dto);
  }

  schedule(dto: Partial<MaintenanceSchedule>): Observable<MaintenanceSchedule> {
    return this.http.post<MaintenanceSchedule>(`${this.apiUrl}/schedule`, dto);
  }

  complete(id: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/complete`, {});
  }

  getByMachine(machineId: number): Observable<MaintenanceRecord[]> {
    return this.http.get<MaintenanceRecord[]>(`${this.apiUrl}/by-machine/${machineId}`);
  }

  getUpcoming(): Observable<MaintenanceSchedule[]> {
    return this.http.get<MaintenanceSchedule[]>(`${this.apiUrl}/upcoming`);
  }
}
