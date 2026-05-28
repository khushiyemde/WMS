import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Attendance, CheckInRequest, CheckOutRequest } from '../models/attendance.model';

@Injectable({ providedIn: 'root' })
export class AttendanceService {
  private api = `${environment.apiUrl}/Attendance`;
  constructor(private http: HttpClient) {}
  checkIn(dto: CheckInRequest): Observable<Attendance> { return this.http.post<Attendance>(`${this.api}/checkin`, dto); }
  checkOut(dto: CheckOutRequest): Observable<Attendance> { return this.http.post<Attendance>(`${this.api}/checkout`, dto); }
  getByEmployee(empId: number): Observable<Attendance[]> { return this.http.get<Attendance[]>(`${this.api}/employee/${empId}`); }
  getToday(empId: number): Observable<Attendance> { return this.http.get<Attendance>(`${this.api}/today/${empId}`); }
}