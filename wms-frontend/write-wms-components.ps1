# ============================================================
# WMS Angular - Write All Standalone Components
# Run from: C:\Users\khush\desktop\WMS\wms-frontend
#   .\write-wms-components.ps1
# ============================================================

function Write-UTF8 {
    param([string]$Path, [string]$Content)

    $resolved = Resolve-Path $Path -ErrorAction SilentlyContinue

    if ($resolved) {
        $fullPath = $resolved.Path
    }
    else {
        $fullPath = Join-Path $pwd $Path
    }

    [System.IO.File]::WriteAllText(
        $fullPath,
        $Content,
        [System.Text.UTF8Encoding]::new($false)
    )
}
function Ensure-UTF8 {
    param([string]$Path, [string]$Content)
    $dir = Split-Path $Path
    if ($dir -and !(Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    [System.IO.File]::WriteAllText("$pwd\$Path", $Content, [System.Text.UTF8Encoding]::new($false))
}

Write-Host "===> Writing models..." -ForegroundColor Cyan

Ensure-UTF8 "src/app/core/models/auth.model.ts" @'
export interface LoginRequest { username: string; password: string; }
export interface LoginResponse {
  token: string; username: string; role: string;
  userId: number; employeeId: number | null; expiry: string;
}
export interface RegisterRequest {
  username: string; password: string; roleId: number; employeeId?: number;
}
'@

Ensure-UTF8 "src/app/core/models/employee.model.ts" @'
export interface Employee {
  employeeId: number; firstName: string; lastName: string;
  email: string; phoneNumber: string; gender: string;
  dob: string; doj: string; departmentId: number;
  departmentName: string; roleId: number; roleName: string; status: string;
}
export interface CreateEmployee {
  firstName: string; lastName: string; email: string;
  phoneNumber: string; gender: string; dob: string;
  doj: string; departmentId: number; roleId: number;
}
export interface UpdateEmployee {
  employeeId: number; firstName: string; lastName: string; phoneNumber: string;
  gender: string; departmentId: number; roleId: number; status: string;
}
'@

Ensure-UTF8 "src/app/core/models/department.model.ts" @'
export interface Department {
  departmentId: number; departmentName: string;
  description: string; createdOn: string;
}
export interface CreateDepartment { departmentName: string; description: string; }
export interface UpdateDepartment { departmentName: string; description: string; }
'@

Ensure-UTF8 "src/app/core/models/attendance.model.ts" @'
export interface Attendance {
  attendanceId: number; empId: number; employeeName: string;
  checkIn: string; checkOut: string | null;
  totalHours: number | null; workMode: string; attendanceDate: string;
}
export interface CheckInRequest { empId: number; workMode: string; }
export interface CheckOutRequest { empId: number; }
'@

Ensure-UTF8 "src/app/core/models/leave.model.ts" @'
export interface Leave {
  leaveId: number; empId: number; employeeName: string;
  leaveType: string; reason: string; fromDate: string;
  toDate: string; status: string; appliedOn: string;
  approvedBy: number | null; approvedOn: string | null;
}
export interface ApplyLeave {
  empId: number; leaveType: string; reason: string;
  fromDate: string; toDate: string;
}
export interface ApproveLeave { leaveId: number; status: string; approvedBy: number; }
'@

Ensure-UTF8 "src/app/core/models/project.model.ts" @'
export interface Project {
  projectId: number; projectName: string; clientId: number | null;
  clientName: string; startDate: string; endDate: string; status: string;
}
export interface CreateProject {
  projectName: string; clientId?: number; startDate?: string; endDate?: string;
}
export interface AssignEmployee { empId: number; projectId: number; }
'@

Ensure-UTF8 "src/app/core/models/announcement.model.ts" @'
export interface Announcement {
  announcementId: number; title: string; message: string;
  createdBy: number; createdOn: string; isActive: boolean;
}
export interface CreateAnnouncement { title: string; message: string; }
'@

# ── Environment files ────────────────────────────────────────
Write-Host "===> Writing environment files..." -ForegroundColor Cyan

New-Item -ItemType Directory -Force -Path "src/environments" | Out-Null

Ensure-UTF8 "src/environments/environment.ts" @'
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5284/api'
};
'@

Ensure-UTF8 "src/environments/environment.prod.ts" @'
export const environment = {
  production: true,
  apiUrl: 'http://localhost:5284/api'
};
'@

# ── Services ─────────────────────────────────────────────────
Write-Host "===> Writing services..." -ForegroundColor Cyan

Ensure-UTF8 "src/app/core/services/auth.service.ts" @'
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
'@

Ensure-UTF8 "src/app/core/services/employee.service.ts" @'
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Employee, CreateEmployee, UpdateEmployee } from '../models/employee.model';

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private api = `${environment.apiUrl}/Employee`;
  constructor(private http: HttpClient) {}
  getAll(): Observable<Employee[]> { return this.http.get<Employee[]>(this.api); }
  getById(id: number): Observable<Employee> { return this.http.get<Employee>(`${this.api}/${id}`); }
  getByDepartment(deptId: number): Observable<Employee[]> { return this.http.get<Employee[]>(`${this.api}/department/${deptId}`); }
  getProjects(id: number): Observable<any[]> { return this.http.get<any[]>(`${this.api}/${id}/projects`); }
  create(dto: CreateEmployee): Observable<Employee> { return this.http.post<Employee>(this.api, dto); }
  update(id: number, dto: UpdateEmployee): Observable<Employee> { return this.http.put<Employee>(`${this.api}/${id}`, dto); }
  delete(id: number): Observable<any> { return this.http.delete(`${this.api}/${id}`); }
}
'@

Ensure-UTF8 "src/app/core/services/department.service.ts" @'
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Department, CreateDepartment, UpdateDepartment } from '../models/department.model';

@Injectable({ providedIn: 'root' })
export class DepartmentService {
  private api = `${environment.apiUrl}/Department`;
  constructor(private http: HttpClient) {}
  getAll(): Observable<Department[]> { return this.http.get<Department[]>(this.api); }
  getById(id: number): Observable<Department> { return this.http.get<Department>(`${this.api}/${id}`); }
  create(dto: CreateDepartment): Observable<Department> { return this.http.post<Department>(this.api, dto); }
  update(id: number, dto: UpdateDepartment): Observable<Department> { return this.http.put<Department>(`${this.api}/${id}`, dto); }
  delete(id: number): Observable<any> { return this.http.delete(`${this.api}/${id}`); }
}
'@

Ensure-UTF8 "src/app/core/services/attendance.service.ts" @'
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
'@

Ensure-UTF8 "src/app/core/services/leave.service.ts" @'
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
'@

Ensure-UTF8 "src/app/core/services/project.service.ts" @'
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Project, CreateProject, AssignEmployee } from '../models/project.model';

@Injectable({ providedIn: 'root' })
export class ProjectService {
  private api = `${environment.apiUrl}/Project`;
  constructor(private http: HttpClient) {}
  getAll(): Observable<Project[]> { return this.http.get<Project[]>(this.api); }
  getById(id: number): Observable<Project> { return this.http.get<Project>(`${this.api}/${id}`); }
  getAssignedEmployees(id: number): Observable<any[]> { return this.http.get<any[]>(`${this.api}/${id}/employees`); }
  create(dto: CreateProject): Observable<Project> { return this.http.post<Project>(this.api, dto); }
  assign(dto: AssignEmployee): Observable<any> { return this.http.post(`${this.api}/assign`, dto); }
  delete(id: number): Observable<any> { return this.http.delete(`${this.api}/${id}`); }
}
'@

Ensure-UTF8 "src/app/core/services/announcement.service.ts" @'
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Announcement, CreateAnnouncement } from '../models/announcement.model';

@Injectable({ providedIn: 'root' })
export class AnnouncementService {
  private api = `${environment.apiUrl}/Announcement`;
  constructor(private http: HttpClient) {}
  getAll(): Observable<Announcement[]> { return this.http.get<Announcement[]>(this.api); }
  create(dto: CreateAnnouncement): Observable<Announcement> { return this.http.post<Announcement>(this.api, dto); }
  delete(id: number): Observable<any> { return this.http.delete(`${this.api}/${id}`); }
}
'@

Ensure-UTF8 "src/app/core/services/dashboard.service.ts" @'
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private api = `${environment.apiUrl}/Dashboard`;
  constructor(private http: HttpClient) {}
  getStats(): Observable<any> { return this.http.get<any>(`${this.api}/stats`); }
  getDepartmentHeadcount(): Observable<any[]> { return this.http.get<any[]>(`${this.api}/department-headcount`); }
}
'@

# ── JWT Interceptor ──────────────────────────────────────────
Write-Host "===> Writing interceptor..." -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path "src/app/core/interceptors" | Out-Null

Ensure-UTF8 "src/app/core/interceptors/jwt.interceptor.ts" @'
import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { AuthService } from '../services/auth.service';

export const jwtInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const token = auth.getToken();
  if (token) {
    req = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }
  return next(req);
};
'@

# ── Auth Guard ───────────────────────────────────────────────
Write-Host "===> Writing guard..." -ForegroundColor Cyan

Ensure-UTF8 "src/app/core/guards/auth.guard.ts" @'
import { inject } from '@angular/core';
import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (!auth.isLoggedIn()) { router.navigate(['/login']); return false; }
  const roles = route.data['roles'] as string[];
  if (roles && !roles.includes(auth.getRole())) { router.navigate(['/dashboard']); return false; }
  return true;
};
'@

# ── main.ts ──────────────────────────────────────────────────
Write-Host "===> Writing main.ts and app routes..." -ForegroundColor Cyan

Ensure-UTF8 "src/app/app.routes.ts" @'
import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent) },
  {
    path: '',
    loadComponent: () => import('./layout/main-layout/main-layout.component').then(m => m.MainLayoutComponent),
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard',     loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent) },
      { path: 'employees',     loadComponent: () => import('./features/employees/employees.component').then(m => m.EmployeesComponent),    canActivate: [authGuard], data: { roles: ['Admin','Manager'] } },
      { path: 'departments',   loadComponent: () => import('./features/departments/departments.component').then(m => m.DepartmentsComponent), canActivate: [authGuard], data: { roles: ['Admin'] } },
      { path: 'attendance',    loadComponent: () => import('./features/attendance/attendance.component').then(m => m.AttendanceComponent) },
      { path: 'leave',         loadComponent: () => import('./features/leave/leave.component').then(m => m.LeaveComponent) },
      { path: 'projects',      loadComponent: () => import('./features/projects/projects.component').then(m => m.ProjectsComponent) },
      { path: 'announcements', loadComponent: () => import('./features/announcements/announcements.component').then(m => m.AnnouncementsComponent) },
    ]
  },
  { path: '**', redirectTo: 'login' }
];
'@

Ensure-UTF8 "src/main.ts" @'
import { bootstrapApplication } from '@angular/platform-browser';
import { AppComponent } from './app/app.component';
import { provideRouter } from '@angular/router';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { routes } from './app/app.routes';
import { jwtInterceptor } from './app/core/interceptors/jwt.interceptor';

bootstrapApplication(AppComponent, {
  providers: [
    provideRouter(routes),
    provideAnimations(),
    provideHttpClient(withInterceptors([jwtInterceptor]))
  ]
}).catch(e => console.error(e));
'@

Ensure-UTF8 "src/app/app.component.ts" @'
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: '<router-outlet></router-outlet>'
})
export class AppComponent { title = 'WMS'; }
'@

# ── Global styles ────────────────────────────────────────────
Write-Host "===> Writing styles..." -ForegroundColor Cyan
Ensure-UTF8 "src/styles.scss" @'
@import '@angular/material/prebuilt-themes/indigo-pink.css';
* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: Roboto, sans-serif; background: #f0f2f5; }
.page { padding: 0; max-width: 1200px; }
.page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px; }
.page-header h1 { font-size: 1.8rem; font-weight: 700; color: #1a237e; margin: 0; }
'@

# ── Layout: MainLayout ───────────────────────────────────────
Write-Host "===> Writing layout components..." -ForegroundColor Cyan

Ensure-UTF8 "src/app/layout/main-layout/main-layout.component.ts" @'
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { HeaderComponent } from '../header/header.component';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, MatSidenavModule, SidebarComponent, HeaderComponent],
  template: `
    <mat-sidenav-container style="height:100vh">
      <mat-sidenav mode="side" opened style="width:240px;background:#1a237e">
        <app-sidebar></app-sidebar>
      </mat-sidenav>
      <mat-sidenav-content style="display:flex;flex-direction:column">
        <app-header></app-header>
        <div style="padding:24px;flex:1;overflow:auto">
          <router-outlet></router-outlet>
        </div>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `
})
export class MainLayoutComponent {}
'@

# ── Layout: Sidebar ──────────────────────────────────────────
Ensure-UTF8 "src/app/layout/sidebar/sidebar.component.ts" @'
import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { NgIf } from '@angular/common';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, NgIf, MatListModule, MatIconModule, MatDividerModule],
  styles: [`
    .logo { display:flex;align-items:center;gap:10px;padding:20px 16px;color:white;font-size:1.3rem;font-weight:700 }
    .logo mat-icon { color:#90caf9;font-size:2rem;width:2rem;height:2rem }
    mat-nav-list a { color:rgba(255,255,255,0.85)!important;margin:2px 8px;border-radius:8px }
    mat-nav-list a:hover, mat-nav-list a.active-link { background:rgba(255,255,255,0.15)!important;color:white!important }
    mat-nav-list a.active-link { border-left:3px solid #90caf9 }
    mat-icon { color:rgba(255,255,255,0.7)!important }
    mat-divider { border-color:rgba(255,255,255,0.15)!important;margin:8px 0 }
  `],
  template: `
    <div style="height:100%;display:flex;flex-direction:column">
      <div class="logo"><mat-icon>business</mat-icon><span>WMS</span></div>
      <mat-divider></mat-divider>
      <mat-nav-list>
        <a mat-list-item routerLink="/dashboard" routerLinkActive="active-link">
          <mat-icon matListItemIcon>dashboard</mat-icon><span matListItemTitle>Dashboard</span>
        </a>
        <a mat-list-item routerLink="/attendance" routerLinkActive="active-link">
          <mat-icon matListItemIcon>access_time</mat-icon><span matListItemTitle>Attendance</span>
        </a>
        <a mat-list-item routerLink="/leave" routerLinkActive="active-link">
          <mat-icon matListItemIcon>event_busy</mat-icon><span matListItemTitle>Leave</span>
        </a>
        <a mat-list-item routerLink="/projects" routerLinkActive="active-link">
          <mat-icon matListItemIcon>work</mat-icon><span matListItemTitle>Projects</span>
        </a>
        <a mat-list-item routerLink="/announcements" routerLinkActive="active-link">
          <mat-icon matListItemIcon>campaign</mat-icon><span matListItemTitle>Announcements</span>
        </a>
        <ng-container *ngIf="isAdminOrManager">
          <mat-divider></mat-divider>
          <a mat-list-item routerLink="/employees" routerLinkActive="active-link">
            <mat-icon matListItemIcon>people</mat-icon><span matListItemTitle>Employees</span>
          </a>
        </ng-container>
        <ng-container *ngIf="isAdmin">
          <a mat-list-item routerLink="/departments" routerLinkActive="active-link">
            <mat-icon matListItemIcon>apartment</mat-icon><span matListItemTitle>Departments</span>
          </a>
        </ng-container>
      </mat-nav-list>
    </div>
  `
})
export class SidebarComponent {
  constructor(private auth: AuthService) {}
  get isAdmin() { return this.auth.isAdmin(); }
  get isAdminOrManager() { return this.auth.isAdmin() || this.auth.isManager(); }
}
'@

# ── Layout: Header ───────────────────────────────────────────
Ensure-UTF8 "src/app/layout/header/header.component.ts" @'
import { Component } from '@angular/core';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [MatToolbarModule, MatButtonModule, MatIconModule, MatMenuModule],
  styles: [`.spacer{flex:1 1 auto} .user{margin-right:12px;font-size:.9rem}`],
  template: `
    <mat-toolbar color="primary">
      <span>Workforce Management System</span>
      <span class="spacer"></span>
      <span class="user">{{ user?.username }} ({{ user?.role }})</span>
      <button mat-icon-button [matMenuTriggerFor]="menu">
        <mat-icon>account_circle</mat-icon>
      </button>
      <mat-menu #menu="matMenu">
        <button mat-menu-item (click)="logout()">
          <mat-icon>logout</mat-icon> Logout
        </button>
      </mat-menu>
    </mat-toolbar>
  `
})
export class HeaderComponent {
  constructor(private auth: AuthService) {}
  get user() { return this.auth.getUser(); }
  logout() { this.auth.logout(); }
}
'@

# ── Login ────────────────────────────────────────────────────
Write-Host "===> Writing feature components..." -ForegroundColor Cyan

Ensure-UTF8 "src/app/features/auth/login/login.component.ts" @'
import { Component } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NgIf } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [NgIf, ReactiveFormsModule, MatCardModule, MatFormFieldModule,
    MatInputModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  styles: [`
    .wrap { height:100vh;display:flex;align-items:center;justify-content:center;
      background:linear-gradient(135deg,#1a237e,#283593) }
    mat-card { width:420px;padding:24px;border-radius:16px!important }
    .title { display:flex;align-items:center;gap:10px;font-size:1.1rem;font-weight:700;color:#1a237e;margin-bottom:4px }
    .fw { width:100%;margin-bottom:12px }
    .btn { height:48px;width:100%;font-size:1rem;margin-top:8px }
    .err { color:#f44336;font-size:.85rem;margin-bottom:10px;text-align:center }
  `],
  template: `
    <div class="wrap">
      <mat-card>
        <div class="title"><mat-icon color="primary">business</mat-icon>Workforce Management System</div>
        <p style="color:#666;margin-bottom:20px;font-size:.9rem">Sign in to your account</p>
        <form [formGroup]="form" (ngSubmit)="login()">
          <mat-form-field appearance="outline" class="fw">
            <mat-label>Username</mat-label>
            <mat-icon matPrefix>person</mat-icon>
            <input matInput formControlName="username">
          </mat-form-field>
          <mat-form-field appearance="outline" class="fw">
            <mat-label>Password</mat-label>
            <mat-icon matPrefix>lock</mat-icon>
            <input matInput [type]="hide?'password':'text'" formControlName="password">
            <button mat-icon-button matSuffix type="button" (click)="hide=!hide">
              <mat-icon>{{hide?'visibility_off':'visibility'}}</mat-icon>
            </button>
          </mat-form-field>
          <div *ngIf="error" class="err">{{error}}</div>
          <button mat-raised-button color="primary" class="btn" type="submit" [disabled]="loading">
            <mat-spinner diameter="20" *ngIf="loading" style="display:inline-block"></mat-spinner>
            <span *ngIf="!loading">Sign In</span>
          </button>
        </form>
      </mat-card>
    </div>
  `
})
export class LoginComponent {
  form = this.fb.group({ username: ['', Validators.required], password: ['', Validators.required] });
  loading = false; error = ''; hide = true;
  constructor(private fb: FormBuilder, private auth: AuthService, private router: Router) {
    if (this.auth.isLoggedIn()) this.router.navigate(['/dashboard']);
  }
  login() {
    if (this.form.invalid) return;
    this.loading = true; this.error = '';
    this.auth.login(this.form.value as any).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (e) => { this.error = e.error?.message || 'Login failed'; this.loading = false; }
    });
  }
}
'@

# ── Dashboard ────────────────────────────────────────────────
Ensure-UTF8 "src/app/features/dashboard/dashboard.component.ts" @'
import { Component, OnInit } from '@angular/core';
import { NgIf, NgFor } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { DashboardService } from '../../core/services/dashboard.service';
import { AnnouncementService } from '../../core/services/announcement.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [NgIf, NgFor, MatCardModule, MatIconModule, MatListModule, MatProgressBarModule],
  styles: [`
    h1 { font-size:1.8rem;font-weight:700;color:#1a237e;margin-bottom:24px }
    .grid { display:grid;grid-template-columns:repeat(auto-fill,minmax(180px,1fr));gap:16px;margin-bottom:24px }
    .kpi { display:flex;align-items:center;gap:16px;padding:20px!important;border-radius:12px!important;color:white }
    .kpi mat-icon { font-size:2.5rem;width:2.5rem;height:2.5rem }
    .val { font-size:2rem;font-weight:700;line-height:1 }
    .lbl { font-size:.8rem;opacity:.85;margin-top:4px }
    .blue{background:#1565c0} .green{background:#2e7d32} .orange{background:#e65100}
    .purple{background:#6a1b9a} .teal{background:#00695c} .red{background:#c62828}
    .card { margin-bottom:20px;border-radius:12px!important }
    .card mat-card-title { display:flex;align-items:center;gap:8px }
    .dept { display:flex;align-items:center;gap:12px;margin-bottom:12px }
    .dname { min-width:120px;font-weight:500 }
    .dcount { min-width:60px;text-align:right;font-size:.85rem;color:#555 }
  `],
  template: `
    <h1>Dashboard</h1>
    <div class="grid" *ngIf="stats">
      <mat-card class="kpi blue"><mat-icon>people</mat-icon><div><div class="val">{{stats.totalEmployees}}</div><div class="lbl">Total Employees</div></div></mat-card>
      <mat-card class="kpi green"><mat-icon>check_circle</mat-icon><div><div class="val">{{stats.activeEmployees}}</div><div class="lbl">Active</div></div></mat-card>
      <mat-card class="kpi orange"><mat-icon>event_busy</mat-icon><div><div class="val">{{stats.pendingLeaves}}</div><div class="lbl">Pending Leaves</div></div></mat-card>
      <mat-card class="kpi purple"><mat-icon>access_time</mat-icon><div><div class="val">{{stats.checkedInToday}}</div><div class="lbl">Checked In</div></div></mat-card>
      <mat-card class="kpi teal"><mat-icon>work</mat-icon><div><div class="val">{{stats.activeProjects}}</div><div class="lbl">Projects</div></div></mat-card>
      <mat-card class="kpi red"><mat-icon>apartment</mat-icon><div><div class="val">{{stats.totalDepartments}}</div><div class="lbl">Departments</div></div></mat-card>
    </div>
    <mat-card class="card" *ngIf="announcements.length">
      <mat-card-header><mat-card-title><mat-icon>campaign</mat-icon>Announcements</mat-card-title></mat-card-header>
      <mat-card-content>
        <mat-list>
          <mat-list-item *ngFor="let a of announcements.slice(0,3)">
            <mat-icon matListItemIcon color="primary">announcement</mat-icon>
            <div matListItemTitle>{{a.title}}</div>
            <div matListItemLine>{{a.message}}</div>
          </mat-list-item>
        </mat-list>
      </mat-card-content>
    </mat-card>
    <mat-card class="card" *ngIf="deptHeadcount.length">
      <mat-card-header><mat-card-title><mat-icon>bar_chart</mat-icon>Department Headcount</mat-card-title></mat-card-header>
      <mat-card-content style="padding-top:12px">
        <div *ngFor="let d of deptHeadcount" class="dept">
          <span class="dname">{{d.departmentName}}</span>
          <mat-progress-bar mode="determinate" [value]="(d.activeCount/(stats?.totalEmployees||1))*100" color="primary" style="flex:1"></mat-progress-bar>
          <span class="dcount">{{d.activeCount}}/{{d.employeeCount}}</span>
        </div>
      </mat-card-content>
    </mat-card>
  `
})
export class DashboardComponent implements OnInit {
  stats: any; deptHeadcount: any[] = []; announcements: any[] = [];
  constructor(private dash: DashboardService, private ann: AnnouncementService) {}
  ngOnInit() {
    this.dash.getStats().subscribe({ next: s => this.stats = s, error: () => {} });
    this.dash.getDepartmentHeadcount().subscribe({ next: d => this.deptHeadcount = d, error: () => {} });
    this.ann.getAll().subscribe({ next: a => this.announcements = a, error: () => {} });
  }
}
'@

# ── Employees ────────────────────────────────────────────────
Ensure-UTF8 "src/app/features/employees/employees.component.ts" @'
import { Component, OnInit, ViewChild } from '@angular/core';
import { NgIf, NgFor } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatPaginatorModule, MatPaginator } from '@angular/material/paginator';
import { MatSortModule, MatSort } from '@angular/material/sort';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { EmployeeService } from '../../core/services/employee.service';
import { DepartmentService } from '../../core/services/department.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [NgIf, NgFor, FormsModule, ReactiveFormsModule,
    MatTableModule, MatPaginatorModule, MatSortModule, MatCardModule,
    MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule,
    MatSelectModule, MatDialogModule, MatSnackBarModule, MatChipsModule, MatTooltipModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin:0}
    .hdr{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
    .search{width:100%;margin-bottom:12px}
    table{width:100%}
    .form-grid{display:grid;grid-template-columns:1fr 1fr;gap:0 16px}
    .fw{width:100%;margin-bottom:8px}
  `],
  template: `
    <div class="hdr">
      <h1>Employees</h1>
      <button mat-raised-button color="primary" *ngIf="isAdmin" (click)="openForm()">
        <mat-icon>add</mat-icon> Add Employee
      </button>
    </div>
    <mat-card>
      <mat-card-content>
        <mat-form-field appearance="outline" class="search">
          <mat-label>Search</mat-label>
          <mat-icon matPrefix>search</mat-icon>
          <input matInput (keyup)="applyFilter($event)" placeholder="Name, email, department...">
        </mat-form-field>
        <table mat-table [dataSource]="dataSource" matSort>
          <ng-container matColumnDef="employeeId"><th mat-header-cell *matHeaderCellDef mat-sort-header>ID</th><td mat-cell *matCellDef="let e">{{e.employeeId}}</td></ng-container>
          <ng-container matColumnDef="name"><th mat-header-cell *matHeaderCellDef>Name</th><td mat-cell *matCellDef="let e">{{e.firstName}} {{e.lastName}}</td></ng-container>
          <ng-container matColumnDef="email"><th mat-header-cell *matHeaderCellDef>Email</th><td mat-cell *matCellDef="let e">{{e.email}}</td></ng-container>
          <ng-container matColumnDef="departmentName"><th mat-header-cell *matHeaderCellDef>Department</th><td mat-cell *matCellDef="let e">{{e.departmentName}}</td></ng-container>
          <ng-container matColumnDef="roleName"><th mat-header-cell *matHeaderCellDef>Role</th><td mat-cell *matCellDef="let e">{{e.roleName}}</td></ng-container>
          <ng-container matColumnDef="status"><th mat-header-cell *matHeaderCellDef>Status</th>
            <td mat-cell *matCellDef="let e"><mat-chip [color]="e.status==='Active'?'primary':'warn'" selected>{{e.status}}</mat-chip></td>
          </ng-container>
          <ng-container matColumnDef="actions"><th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let e">
              <button mat-icon-button color="primary" (click)="openForm(e)" matTooltip="Edit"><mat-icon>edit</mat-icon></button>
              <button mat-icon-button color="warn" *ngIf="isAdmin" (click)="delete(e)" matTooltip="Delete"><mat-icon>delete</mat-icon></button>
            </td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="cols"></tr>
          <tr mat-row *matRowDef="let r; columns:cols"></tr>
        </table>
        <mat-paginator [pageSizeOptions]="[10,25,50]" showFirstLastButtons></mat-paginator>
      </mat-card-content>
    </mat-card>

    <ng-template #dlg>
      <h2 mat-dialog-title>{{editing?'Edit':'Add'}} Employee</h2>
      <mat-dialog-content [formGroup]="form" style="padding-top:8px">
        <div class="form-grid">
          <mat-form-field appearance="outline" class="fw"><mat-label>First Name</mat-label><input matInput formControlName="firstName"></mat-form-field>
          <mat-form-field appearance="outline" class="fw"><mat-label>Last Name</mat-label><input matInput formControlName="lastName"></mat-form-field>
          <mat-form-field appearance="outline" class="fw" *ngIf="!editing"><mat-label>Email</mat-label><input matInput formControlName="email"></mat-form-field>
          <mat-form-field appearance="outline" class="fw"><mat-label>Phone</mat-label><input matInput formControlName="phoneNumber"></mat-form-field>
          <mat-form-field appearance="outline" class="fw"><mat-label>Gender</mat-label>
            <mat-select formControlName="gender"><mat-option value="M">Male</mat-option><mat-option value="F">Female</mat-option></mat-select>
          </mat-form-field>
          <mat-form-field appearance="outline" class="fw"><mat-label>Department</mat-label>
            <mat-select formControlName="departmentId">
              <mat-option *ngFor="let d of depts" [value]="d.departmentId">{{d.departmentName}}</mat-option>
            </mat-select>
          </mat-form-field>
          <mat-form-field appearance="outline" class="fw"><mat-label>Role</mat-label>
            <mat-select formControlName="roleId"><mat-option [value]="1">Admin</mat-option><mat-option [value]="2">Manager</mat-option><mat-option [value]="3">Employee</mat-option></mat-select>
          </mat-form-field>
          <mat-form-field appearance="outline" class="fw" *ngIf="editing"><mat-label>Status</mat-label>
            <mat-select formControlName="status"><mat-option value="Active">Active</mat-option><mat-option value="Inactive">Inactive</mat-option></mat-select>
          </mat-form-field>
        </div>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancel</button>
        <button mat-raised-button color="primary" (click)="save()">Save</button>
      </mat-dialog-actions>
    </ng-template>
  `
})
export class EmployeesComponent implements OnInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;
  @ViewChild('dlg') dlg: any;
  cols = ['employeeId','name','email','departmentName','roleName','status','actions'];
  dataSource = new MatTableDataSource<any>([]);
  depts: any[] = []; editing = false; editId = 0;
  form = this.fb.group({
    firstName:['',Validators.required], lastName:['',Validators.required],
    email:[''], phoneNumber:[''], gender:['M'],
    dob:['2000-01-01'], doj:[new Date().toISOString().split('T')[0]],
    departmentId:[1,Validators.required], roleId:[3], status:['Active']
  });
  constructor(private empSvc: EmployeeService, private deptSvc: DepartmentService,
    private auth: AuthService, private dialog: MatDialog, private snack: MatSnackBar, private fb: FormBuilder) {}
  get isAdmin() { return this.auth.isAdmin(); }
  ngOnInit() { this.load(); this.deptSvc.getAll().subscribe(d => this.depts = d); }
  load() { this.empSvc.getAll().subscribe(d => { this.dataSource.data = d; setTimeout(() => { this.dataSource.paginator = this.paginator; this.dataSource.sort = this.sort; }); }); }
  applyFilter(e: Event) { this.dataSource.filter = (e.target as HTMLInputElement).value.trim().toLowerCase(); }
  openForm(emp?: any) {
    this.editing = !!emp; this.editId = emp?.employeeId ?? 0;
    emp ? this.form.patchValue(emp) : this.form.reset({gender:'M',dob:'2000-01-01',doj:new Date().toISOString().split('T')[0],departmentId:1,roleId:3,status:'Active'});
    this.dialog.open(this.dlg, {width:'600px'});
  }
  save() {
    if (this.form.invalid) return;
    const obs = this.editing ? this.empSvc.update(this.editId, this.form.value as any) : this.empSvc.create(this.form.value as any);
    obs.subscribe({ next: () => { this.snack.open('Saved!','OK',{duration:2000}); this.dialog.closeAll(); this.load(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  delete(emp: any) {
    if (!confirm(`Delete ${emp.firstName} ${emp.lastName}?`)) return;
    this.empSvc.delete(emp.employeeId).subscribe({ next: () => { this.snack.open('Deleted','OK',{duration:2000}); this.load(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
}
'@

# ── Departments ──────────────────────────────────────────────
Ensure-UTF8 "src/app/features/departments/departments.component.ts" @'
import { Component, OnInit, ViewChild } from '@angular/core';
import { NgFor, NgIf } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { DepartmentService } from '../../core/services/department.service';

@Component({
  selector: 'app-departments',
  standalone: true,
  imports: [NgFor, NgIf, ReactiveFormsModule, MatCardModule, MatButtonModule,
    MatIconModule, MatFormFieldModule, MatInputModule, MatDialogModule, MatSnackBarModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin:0}
    .hdr{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
    .grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(280px,1fr));gap:16px}
    .fw{width:100%;margin-bottom:12px}
  `],
  template: `
    <div class="hdr"><h1>Departments</h1>
      <button mat-raised-button color="primary" (click)="openForm()"><mat-icon>add</mat-icon> Add</button>
    </div>
    <div class="grid">
      <mat-card *ngFor="let d of depts" style="border-radius:12px">
        <mat-card-header>
          <mat-icon mat-card-avatar color="primary">apartment</mat-icon>
          <mat-card-title>{{d.departmentName}}</mat-card-title>
          <mat-card-subtitle>{{d.description}}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-actions>
          <button mat-icon-button color="primary" (click)="openForm(d)"><mat-icon>edit</mat-icon></button>
          <button mat-icon-button color="warn" (click)="delete(d)"><mat-icon>delete</mat-icon></button>
        </mat-card-actions>
      </mat-card>
    </div>
    <ng-template #dlg>
      <h2 mat-dialog-title>{{editing?'Edit':'Add'}} Department</h2>
      <mat-dialog-content [formGroup]="form" style="padding-top:8px">
        <mat-form-field appearance="outline" class="fw"><mat-label>Name</mat-label><input matInput formControlName="departmentName"></mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>Description</mat-label><textarea matInput formControlName="description" rows="3"></textarea></mat-form-field>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancel</button>
        <button mat-raised-button color="primary" (click)="save()">Save</button>
      </mat-dialog-actions>
    </ng-template>
  `
})
export class DepartmentsComponent implements OnInit {
  @ViewChild('dlg') dlg: any;
  depts: any[] = []; editing = false; editId = 0;
  form = this.fb.group({ departmentName: ['', Validators.required], description: [''] });
  constructor(private svc: DepartmentService, private dialog: MatDialog, private snack: MatSnackBar, private fb: FormBuilder) {}
  ngOnInit() { this.load(); }
  load() { this.svc.getAll().subscribe(d => this.depts = d); }
  openForm(d?: any) {
    this.editing = !!d; this.editId = d?.departmentId ?? 0;
    d ? this.form.patchValue(d) : this.form.reset();
    this.dialog.open(this.dlg, {width:'400px'});
  }
  save() {
    if (this.form.invalid) return;
    const obs = this.editing ? this.svc.update(this.editId, this.form.value as any) : this.svc.create(this.form.value as any);
    obs.subscribe({ next: () => { this.snack.open('Saved!','OK',{duration:2000}); this.dialog.closeAll(); this.load(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  delete(d: any) {
    if (!confirm(`Delete ${d.departmentName}?`)) return;
    this.svc.delete(d.departmentId).subscribe({ next: () => { this.snack.open('Deleted','OK',{duration:2000}); this.load(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
}
'@

# ── Attendance ───────────────────────────────────────────────
Ensure-UTF8 "src/app/features/attendance/attendance.component.ts" @'
import { Component, OnInit, OnDestroy } from '@angular/core';
import { NgIf, NgFor, DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatChipsModule } from '@angular/material/chips';
import { MatTableModule } from '@angular/material/table';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { AttendanceService } from '../../core/services/attendance.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-attendance',
  standalone: true,
  imports: [NgIf, NgFor, FormsModule, DatePipe, DecimalPipe,
    MatCardModule, MatButtonModule, MatIconModule, MatTabsModule,
    MatSelectModule, MatFormFieldModule, MatChipsModule, MatTableModule, MatSnackBarModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin-bottom:20px}
    .row{display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:16px}
    .time{font-size:3rem;font-weight:300;color:#1a237e}
    .date{color:#666;margin-top:4px}
    .acts{display:flex;gap:12px;align-items:center;flex-wrap:wrap}
    .chips{display:flex;gap:8px;margin-top:16px;flex-wrap:wrap}
    .tab{padding:20px 0}
    table{width:100%}
  `],
  template: `
    <h1>Attendance</h1>
    <mat-tab-group>
      <mat-tab label="Today">
        <div class="tab">
          <mat-card style="border-radius:12px;padding:8px">
            <mat-card-content>
              <div class="row">
                <div>
                  <div class="time">{{now | date:'HH:mm:ss'}}</div>
                  <div class="date">{{now | date:'EEEE, MMMM d, y'}}</div>
                </div>
                <div class="acts">
                  <mat-form-field appearance="outline">
                    <mat-label>Work Mode</mat-label>
                    <mat-select [(ngModel)]="workMode">
                      <mat-option value="WFO">WFO</mat-option>
                      <mat-option value="WFH">WFH</mat-option>
                      <mat-option value="Hybrid">Hybrid</mat-option>
                    </mat-select>
                  </mat-form-field>
                  <button mat-raised-button color="primary" (click)="checkIn()" [disabled]="!!todayRecord">Check In</button>
                  <button mat-raised-button color="accent" (click)="checkOut()" [disabled]="!todayRecord||!!todayRecord?.checkOut">Check Out</button>
                </div>
              </div>
              <div class="chips" *ngIf="todayRecord">
                <mat-chip color="primary" selected>In: {{todayRecord.checkIn | date:'HH:mm'}}</mat-chip>
                <mat-chip *ngIf="todayRecord.checkOut" color="accent" selected>Out: {{todayRecord.checkOut | date:'HH:mm'}}</mat-chip>
                <mat-chip *ngIf="todayRecord.totalHours" selected>{{todayRecord.totalHours | number:'1.1-1'}} hrs</mat-chip>
              </div>
            </mat-card-content>
          </mat-card>
        </div>
      </mat-tab>
      <mat-tab label="History">
        <div class="tab">
          <table mat-table [dataSource]="history">
            <ng-container matColumnDef="attendanceDate"><th mat-header-cell *matHeaderCellDef>Date</th><td mat-cell *matCellDef="let r">{{r.attendanceDate | date:'dd MMM yyyy'}}</td></ng-container>
            <ng-container matColumnDef="checkIn"><th mat-header-cell *matHeaderCellDef>Check In</th><td mat-cell *matCellDef="let r">{{r.checkIn | date:'HH:mm'}}</td></ng-container>
            <ng-container matColumnDef="checkOut"><th mat-header-cell *matHeaderCellDef>Check Out</th><td mat-cell *matCellDef="let r">{{r.checkOut?(r.checkOut|date:'HH:mm'):'-'}}</td></ng-container>
            <ng-container matColumnDef="totalHours"><th mat-header-cell *matHeaderCellDef>Hours</th><td mat-cell *matCellDef="let r">{{r.totalHours?(r.totalHours|number:'1.1-1'):'-'}}</td></ng-container>
            <ng-container matColumnDef="workMode"><th mat-header-cell *matHeaderCellDef>Mode</th><td mat-cell *matCellDef="let r">{{r.workMode}}</td></ng-container>
            <tr mat-header-row *matHeaderRowDef="hCols"></tr>
            <tr mat-row *matRowDef="let r; columns:hCols"></tr>
          </table>
        </div>
      </mat-tab>
    </mat-tab-group>
  `
})
export class AttendanceComponent implements OnInit, OnDestroy {
  todayRecord: any = null; workMode = 'WFO'; now = new Date();
  history: any[] = []; hCols = ['attendanceDate','checkIn','checkOut','totalHours','workMode'];
  private timer: any;
  constructor(private svc: AttendanceService, private auth: AuthService, private snack: MatSnackBar) {}
  get empId() { return this.auth.getEmployeeId(); }
  ngOnInit() {
    this.timer = setInterval(() => this.now = new Date(), 1000);
    if (this.empId) {
      this.svc.getToday(this.empId).subscribe({ next: r => this.todayRecord = r, error: () => {} });
      this.svc.getByEmployee(this.empId).subscribe({ next: r => this.history = r, error: () => {} });
    }
  }
  ngOnDestroy() { clearInterval(this.timer); }
  checkIn() {
    if (!this.empId) return;
    this.svc.checkIn({empId:this.empId, workMode:this.workMode}).subscribe({
      next: r => { this.todayRecord = r; this.snack.open('Checked in!','OK',{duration:2000}); },
      error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000})
    });
  }
  checkOut() {
    if (!this.empId) return;
    this.svc.checkOut({empId:this.empId}).subscribe({
      next: r => { this.todayRecord = r; this.snack.open('Checked out!','OK',{duration:2000}); },
      error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000})
    });
  }
}
'@

# ── Leave ────────────────────────────────────────────────────
Ensure-UTF8 "src/app/features/leave/leave.component.ts" @'
import { Component, OnInit, ViewChild } from '@angular/core';
import { NgIf, NgFor, DatePipe } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatChipsModule } from '@angular/material/chips';
import { LeaveService } from '../../core/services/leave.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-leave',
  standalone: true,
  imports: [NgIf, NgFor, DatePipe, ReactiveFormsModule,
    MatTableModule, MatCardModule, MatButtonModule, MatIconModule,
    MatTabsModule, MatFormFieldModule, MatInputModule, MatSelectModule,
    MatDatepickerModule, MatNativeDateModule, MatDialogModule, MatSnackBarModule, MatChipsModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin:0}
    .hdr{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
    .tab{padding:16px 0} .fw{width:100%;margin-bottom:8px}
    .drow{display:flex;gap:16px} table{width:100%}
    button+button{margin-left:8px}
  `],
  template: `
    <div class="hdr"><h1>Leave Management</h1>
      <button mat-raised-button color="primary" (click)="openApply()"><mat-icon>add</mat-icon> Apply</button>
    </div>
    <mat-tab-group>
      <mat-tab label="My Leaves">
        <div class="tab">
          <table mat-table [dataSource]="myLeaves">
            <ng-container matColumnDef="leaveType"><th mat-header-cell *matHeaderCellDef>Type</th><td mat-cell *matCellDef="let l">{{l.leaveType}}</td></ng-container>
            <ng-container matColumnDef="fromDate"><th mat-header-cell *matHeaderCellDef>From</th><td mat-cell *matCellDef="let l">{{l.fromDate|date}}</td></ng-container>
            <ng-container matColumnDef="toDate"><th mat-header-cell *matHeaderCellDef>To</th><td mat-cell *matCellDef="let l">{{l.toDate|date}}</td></ng-container>
            <ng-container matColumnDef="status"><th mat-header-cell *matHeaderCellDef>Status</th>
              <td mat-cell *matCellDef="let l"><mat-chip [color]="clr(l.status)" selected>{{l.status}}</mat-chip></td>
            </ng-container>
            <ng-container matColumnDef="actions"><th mat-header-cell *matHeaderCellDef>Actions</th>
              <td mat-cell *matCellDef="let l">
                <button mat-icon-button color="warn" *ngIf="l.status==='Pending'" (click)="cancel(l.leaveId)"><mat-icon>cancel</mat-icon></button>
              </td>
            </ng-container>
            <tr mat-header-row *matHeaderRowDef="myCols"></tr>
            <tr mat-row *matRowDef="let r; columns:myCols"></tr>
          </table>
        </div>
      </mat-tab>
      <mat-tab label="Pending Approvals" *ngIf="isManager">
        <div class="tab">
          <table mat-table [dataSource]="pending">
            <ng-container matColumnDef="employeeName"><th mat-header-cell *matHeaderCellDef>Employee</th><td mat-cell *matCellDef="let l">{{l.employeeName}}</td></ng-container>
            <ng-container matColumnDef="leaveType"><th mat-header-cell *matHeaderCellDef>Type</th><td mat-cell *matCellDef="let l">{{l.leaveType}}</td></ng-container>
            <ng-container matColumnDef="fromDate"><th mat-header-cell *matHeaderCellDef>From</th><td mat-cell *matCellDef="let l">{{l.fromDate|date}}</td></ng-container>
            <ng-container matColumnDef="toDate"><th mat-header-cell *matHeaderCellDef>To</th><td mat-cell *matCellDef="let l">{{l.toDate|date}}</td></ng-container>
            <ng-container matColumnDef="actions"><th mat-header-cell *matHeaderCellDef>Actions</th>
              <td mat-cell *matCellDef="let l">
                <button mat-raised-button color="primary" (click)="approve(l.leaveId,'Approved')">Approve</button>
                <button mat-raised-button color="warn" (click)="approve(l.leaveId,'Rejected')">Reject</button>
              </td>
            </ng-container>
            <tr mat-header-row *matHeaderRowDef="pendCols"></tr>
            <tr mat-row *matRowDef="let r; columns:pendCols"></tr>
          </table>
        </div>
      </mat-tab>
    </mat-tab-group>

    <ng-template #applyDlg>
      <h2 mat-dialog-title>Apply for Leave</h2>
      <mat-dialog-content [formGroup]="leaveForm" style="padding-top:8px;min-width:380px">
        <mat-form-field appearance="outline" class="fw"><mat-label>Leave Type</mat-label>
          <mat-select formControlName="leaveType">
            <mat-option value="Sick Leave">Sick Leave</mat-option>
            <mat-option value="Casual Leave">Casual Leave</mat-option>
            <mat-option value="Earned Leave">Earned Leave</mat-option>
          </mat-select>
        </mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>Reason</mat-label><textarea matInput formControlName="reason" rows="2"></textarea></mat-form-field>
        <div class="drow">
          <mat-form-field appearance="outline"><mat-label>From</mat-label><input matInput [matDatepicker]="fp" formControlName="fromDate"><mat-datepicker-toggle matSuffix [for]="fp"></mat-datepicker-toggle><mat-datepicker #fp></mat-datepicker></mat-form-field>
          <mat-form-field appearance="outline"><mat-label>To</mat-label><input matInput [matDatepicker]="tp" formControlName="toDate"><mat-datepicker-toggle matSuffix [for]="tp"></mat-datepicker-toggle><mat-datepicker #tp></mat-datepicker></mat-form-field>
        </div>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancel</button>
        <button mat-raised-button color="primary" (click)="submit()">Submit</button>
      </mat-dialog-actions>
    </ng-template>
  `
})
export class LeaveComponent implements OnInit {
  @ViewChild('applyDlg') applyDlg: any;
  myLeaves: any[] = []; pending: any[] = [];
  myCols = ['leaveType','fromDate','toDate','status','actions'];
  pendCols = ['employeeName','leaveType','fromDate','toDate','actions'];
  leaveForm = this.fb.group({ leaveType:['Sick Leave',Validators.required], reason:[''], fromDate:[null,Validators.required], toDate:[null,Validators.required] });
  constructor(private svc: LeaveService, private auth: AuthService, private dialog: MatDialog, private snack: MatSnackBar, private fb: FormBuilder) {}
  get isManager() { return this.auth.isAdmin() || this.auth.isManager(); }
  ngOnInit() {
    const id = this.auth.getEmployeeId();
    if (id) this.svc.getByEmployee(id).subscribe({ next: l => this.myLeaves = l, error: () => {} });
    if (this.isManager) this.svc.getPending().subscribe({ next: l => this.pending = l, error: () => {} });
  }
  openApply() { this.leaveForm.reset({leaveType:'Sick Leave'}); this.dialog.open(this.applyDlg, {width:'480px'}); }
  submit() {
    const id = this.auth.getEmployeeId();
    if (!id) { this.snack.open('No employee linked','OK',{duration:3000}); return; }
    const v = this.leaveForm.value;
    const dto = { empId:id, leaveType:v.leaveType, reason:v.reason||'', fromDate:new Date(v.fromDate!).toISOString(), toDate:new Date(v.toDate!).toISOString() };
    this.svc.apply(dto as any).subscribe({ next: () => { this.snack.open('Applied!','OK',{duration:2000}); this.dialog.closeAll(); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  approve(id: number, status: string) {
    const approvedBy = this.auth.getEmployeeId() ?? this.auth.getUserId();
    this.svc.approve({leaveId:id, status, approvedBy}).subscribe({ next: () => { this.snack.open(`${status}!`,'OK',{duration:2000}); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  cancel(id: number) { this.svc.cancel(id).subscribe({ next: () => { this.snack.open('Cancelled','OK',{duration:2000}); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) }); }
  clr(s: string) { return s==='Approved'?'primary':s==='Rejected'?'warn':'accent'; }
}
'@

# ── Projects ─────────────────────────────────────────────────
Ensure-UTF8 "src/app/features/projects/projects.component.ts" @'
import { Component, OnInit, ViewChild } from '@angular/core';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { ProjectService } from '../../core/services/project.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe, ReactiveFormsModule, MatCardModule, MatButtonModule,
    MatIconModule, MatFormFieldModule, MatInputModule, MatDatepickerModule,
    MatNativeDateModule, MatDialogModule, MatSnackBarModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin:0}
    .hdr{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
    .grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(300px,1fr));gap:16px}
    .fw{width:100%;margin-bottom:8px}
  `],
  template: `
    <div class="hdr"><h1>Projects</h1>
      <button mat-raised-button color="primary" *ngIf="isManager" (click)="openForm()"><mat-icon>add</mat-icon> New Project</button>
    </div>
    <div class="grid">
      <mat-card *ngFor="let p of projects" style="border-radius:12px">
        <mat-card-header>
          <mat-icon mat-card-avatar>work</mat-icon>
          <mat-card-title>{{p.projectName}}</mat-card-title>
          <mat-card-subtitle>{{p.clientName||'No Client'}} — {{p.status}}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p *ngIf="p.startDate" style="font-size:.9rem;color:#555;margin-top:8px"><strong>Start:</strong> {{p.startDate|date}}</p>
          <p *ngIf="p.endDate" style="font-size:.9rem;color:#555"><strong>End:</strong> {{p.endDate|date}}</p>
        </mat-card-content>
        <mat-card-actions>
          <button mat-icon-button color="warn" *ngIf="isAdmin" (click)="delete(p)"><mat-icon>delete</mat-icon></button>
        </mat-card-actions>
      </mat-card>
    </div>
    <ng-template #dlg>
      <h2 mat-dialog-title>New Project</h2>
      <mat-dialog-content [formGroup]="form" style="padding-top:8px;min-width:360px">
        <mat-form-field appearance="outline" class="fw"><mat-label>Project Name</mat-label><input matInput formControlName="projectName"></mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>Start Date</mat-label><input matInput [matDatepicker]="sp" formControlName="startDate"><mat-datepicker-toggle matSuffix [for]="sp"></mat-datepicker-toggle><mat-datepicker #sp></mat-datepicker></mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>End Date</mat-label><input matInput [matDatepicker]="ep" formControlName="endDate"><mat-datepicker-toggle matSuffix [for]="ep"></mat-datepicker-toggle><mat-datepicker #ep></mat-datepicker></mat-form-field>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancel</button>
        <button mat-raised-button color="primary" (click)="save()">Create</button>
      </mat-dialog-actions>
    </ng-template>
  `
})
export class ProjectsComponent implements OnInit {
  @ViewChild('dlg') dlg: any;
  projects: any[] = [];
  form = this.fb.group({ projectName:['',Validators.required], startDate:[null], endDate:[null] });
  constructor(private svc: ProjectService, private auth: AuthService, private dialog: MatDialog, private snack: MatSnackBar, private fb: FormBuilder) {}
  get isAdmin() { return this.auth.isAdmin(); }
  get isManager() { return this.auth.isAdmin() || this.auth.isManager(); }
  ngOnInit() { this.svc.getAll().subscribe(p => this.projects = p); }
  openForm() { this.form.reset(); this.dialog.open(this.dlg, {width:'400px'}); }
  save() {
    if (this.form.invalid) return;
    this.svc.create(this.form.value as any).subscribe({ next: () => { this.snack.open('Created!','OK',{duration:2000}); this.dialog.closeAll(); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  delete(p: any) {
    if (!confirm(`Delete ${p.projectName}?`)) return;
    this.svc.delete(p.projectId).subscribe({ next: () => { this.snack.open('Deleted','OK',{duration:2000}); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
}
'@

# ── Announcements ────────────────────────────────────────────
Ensure-UTF8 "src/app/features/announcements/announcements.component.ts" @'
import { Component, OnInit, ViewChild } from '@angular/core';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { AnnouncementService } from '../../core/services/announcement.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-announcements',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe, ReactiveFormsModule, MatCardModule, MatButtonModule,
    MatIconModule, MatFormFieldModule, MatInputModule, MatDialogModule, MatSnackBarModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin:0}
    .hdr{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
    .list{display:flex;flex-direction:column;gap:16px;max-width:900px}
    .fw{width:100%;margin-bottom:8px}
  `],
  template: `
    <div class="hdr"><h1>Announcements</h1>
      <button mat-raised-button color="primary" *ngIf="isAdmin" (click)="openForm()"><mat-icon>add</mat-icon> New</button>
    </div>
    <div class="list">
      <mat-card *ngFor="let a of announcements" style="border-radius:12px">
        <mat-card-header>
          <mat-icon mat-card-avatar color="primary">campaign</mat-icon>
          <mat-card-title>{{a.title}}</mat-card-title>
          <mat-card-subtitle>{{a.createdOn | date:'medium'}}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content><p style="margin-top:8px">{{a.message}}</p></mat-card-content>
        <mat-card-actions *ngIf="isAdmin">
          <button mat-icon-button color="warn" (click)="delete(a)"><mat-icon>delete</mat-icon></button>
        </mat-card-actions>
      </mat-card>
      <mat-card *ngIf="!announcements.length" style="border-radius:12px">
        <mat-card-content><p style="text-align:center;color:#999;padding:20px">No announcements yet.</p></mat-card-content>
      </mat-card>
    </div>
    <ng-template #dlg>
      <h2 mat-dialog-title>New Announcement</h2>
      <mat-dialog-content [formGroup]="form" style="padding-top:8px;min-width:400px">
        <mat-form-field appearance="outline" class="fw"><mat-label>Title</mat-label><input matInput formControlName="title"></mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>Message</mat-label><textarea matInput formControlName="message" rows="4"></textarea></mat-form-field>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancel</button>
        <button mat-raised-button color="primary" (click)="save()">Post</button>
      </mat-dialog-actions>
    </ng-template>
  `
})
export class AnnouncementsComponent implements OnInit {
  @ViewChild('dlg') dlg: any;
  announcements: any[] = [];
  form = this.fb.group({ title:['',Validators.required], message:['',Validators.required] });
  constructor(private svc: AnnouncementService, private auth: AuthService, private dialog: MatDialog, private snack: MatSnackBar, private fb: FormBuilder) {}
  get isAdmin() { return this.auth.isAdmin(); }
  ngOnInit() { this.svc.getAll().subscribe({ next: a => this.announcements = a, error: () => {} }); }
  openForm() { this.form.reset(); this.dialog.open(this.dlg, {width:'480px'}); }
  save() {
    if (this.form.invalid) return;
    this.svc.create(this.form.value as any).subscribe({ next: () => { this.snack.open('Posted!','OK',{duration:2000}); this.dialog.closeAll(); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  delete(a: any) {
    if (!confirm('Delete?')) return;
    this.svc.delete(a.announcementId).subscribe({ next: () => { this.snack.open('Deleted','OK',{duration:2000}); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
}
'@

# ── Reports placeholder ──────────────────────────────────────
Ensure-UTF8 "src/app/features/reports/reports.component.ts" @'
import { Component } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [MatCardModule, MatIconModule],
  template: `
    <h1 style="font-size:1.8rem;font-weight:700;color:#1a237e;margin-bottom:24px">Reports</h1>
    <mat-card style="max-width:500px;border-radius:12px">
      <mat-card-content style="padding:40px;text-align:center">
        <mat-icon style="font-size:4rem;width:4rem;height:4rem;color:#90caf9">assessment</mat-icon>
        <p style="margin-top:16px;color:#666">Report downloads require a Report API endpoint on the backend.</p>
      </mat-card-content>
    </mat-card>
  `
})
export class ReportsComponent {}
'@

# ── Final build ──────────────────────────────────────────────
Write-Host ""
Write-Host "===> All files written! Building..." -ForegroundColor Cyan
Remove-Item -Recurse -Force .angular -ErrorAction SilentlyContinue
ng build --configuration development

Write-Host ""
Write-Host "================================================" -ForegroundColor Green
Write-Host "  Done! Run: ng serve" -ForegroundColor Green
Write-Host "  Open:  http://localhost:4200" -ForegroundColor Yellow
Write-Host "================================================" -ForegroundColor Green