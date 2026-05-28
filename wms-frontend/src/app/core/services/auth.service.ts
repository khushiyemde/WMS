import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse } from '../models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private api = `${environment.apiUrl}/Auth`;
  private currentUserSubject = new BehaviorSubject<LoginResponse | null>(this.getStoredUser());
  currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient, private router: Router) {}

  login(dto: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.api}/login`, dto).pipe(
      tap(res => {
        localStorage.setItem('wms_user', JSON.stringify(res));
        localStorage.setItem('wms_token', res.token);
        this.currentUserSubject.next(res);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('wms_user');
    localStorage.removeItem('wms_token');
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null { return localStorage.getItem('wms_token'); }
  getUser(): LoginResponse | null { return this.currentUserSubject.value; }
  getRole(): string { return this.getUser()?.role ?? ''; }
  getEmployeeId(): number | null { return this.getUser()?.employeeId ?? null; }
  getUserId(): number { return this.getUser()?.userId ?? 0; }
  isLoggedIn(): boolean { return !!this.getToken(); }
  isAdmin(): boolean { return this.getRole() === 'Admin'; }
  isManager(): boolean { return this.getRole() === 'Manager'; }

  private getStoredUser(): LoginResponse | null {
    try { const u = localStorage.getItem('wms_user'); return u ? JSON.parse(u) : null; }
    catch { return null; }
  }
}