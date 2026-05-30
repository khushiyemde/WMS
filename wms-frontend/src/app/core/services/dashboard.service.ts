import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private api = `${environment.apiUrl}/Dashboard`;

  constructor(private http: HttpClient) {}

  getStats(): Observable<any> {
    return this.http.get(`${this.api}/stats`);
  }

  getDepartmentHeadcount(): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/department-headcount`);
  }

  getAttendanceChart(): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/attendance-chart?days=7`);
  }

  getLeaveSummary(): Observable<any> {
    return this.http.get(`${this.api}/leave-summary`);
  }

  getMonthlyTrend(): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/monthly-trend?months=5`);
  }

  getRecentActivity(): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/recent-activity?count=10`);
  }
}