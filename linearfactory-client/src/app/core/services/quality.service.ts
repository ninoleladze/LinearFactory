import { Payload } from '../models/payload.model';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { QualityInspection, DefectReport, QualityMetrics, InspectionResult } from '../models/quality.model';

@Injectable({ providedIn: 'root' })
export class QualityService {
  private apiUrl = `${environment.apiUrl}/quality`;

  constructor(private http: HttpClient) {}

  createInspection(dto: Payload<QualityInspection>): Observable<QualityInspection> {
    return this.http.post<QualityInspection>(this.apiUrl, dto);
  }

  submitResult(id: number, dto: { result: InspectionResult; notes?: string }): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/result`, dto);
  }

  createDefectReport(dto: Partial<DefectReport>): Observable<DefectReport> {
    return this.http.post<DefectReport>(`${this.apiUrl}/defects`, dto);
  }

  getByOrder(orderId: number): Observable<QualityInspection[]> {
    return this.http.get<QualityInspection[]>(`${this.apiUrl}/by-order/${orderId}`);
  }

  getDefectReports(severity?: string): Observable<DefectReport[]> {
    const url = severity ? `${this.apiUrl}/defects?severity=${severity}` : `${this.apiUrl}/defects`;
    return this.http.get<DefectReport[]>(url);
  }

  getMetrics(): Observable<QualityMetrics> {
    return this.http.get<QualityMetrics>(`${this.apiUrl}/metrics`);
  }
}
