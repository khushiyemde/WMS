import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Leave, ApplyLeave, ApproveLeave } from '../models/leave.model';

@Injectable({ providedIn: 'root' })
export class LeaveService {
  private api = `${environment.apiUrl}/Leave`;
  constructor(private http: HttpClient) {}
  apply(dto: ApplyLeave): Observable<Leave> { return this.http.post<Leave>(`${this.api}/apply`, dto); }
  approve(dto: ApproveLeave): Observable<Leave> { return this.http.put<Leave>(`${this.api}/approve`, dto); }
  cancel(leaveId: number): Observable<any> { return this.http.put(`${this.api}/cancel/${leaveId}`, {}); }
  getByEmployee(empId: number): Observable<Leave[]> { return this.http.get<Leave[]>(`${this.api}/employee/${empId}`); }
  getPending(): Observable<Leave[]> { return this.http.get<Leave[]>(`${this.api}/pending`); }
}