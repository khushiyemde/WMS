import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { LoginComponent } from './features/auth/login/login.component';
import { MainLayoutComponent } from './layout/main-layout/main-layout.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { EmployeesComponent } from './features/employees/employees.component';
import { DepartmentsComponent } from './features/departments/departments.component';
import { AttendanceComponent } from './features/attendance/attendance.component';
import { LeaveComponent } from './features/leave/leave.component';
import { ProjectsComponent } from './features/projects/projects.component';
import { AnnouncementsComponent } from './features/announcements/announcements.component';
import { ReportsComponent } from './features/reports/reports.component';
import { AuditLogComponent } from './features/audit-logs/audit-log/audit-log.component';

const routes: Routes = [
  { path: 'login', component: LoginComponent },
  {
    path: '', component: MainLayoutComponent, canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard',      component: DashboardComponent },
      { path: 'employees',      component: EmployeesComponent,     canActivate: [authGuard], data: { roles: ['Admin','Manager'] } },
      { path: 'departments',    component: DepartmentsComponent,   canActivate: [authGuard], data: { roles: ['Admin'] } },
      { path: 'attendance',     component: AttendanceComponent },
      { path: 'leave',          component: LeaveComponent },
      { path: 'projects',       component: ProjectsComponent },
      { path: 'announcements',  component: AnnouncementsComponent },
      { path: 'reports',        component: ReportsComponent,       canActivate: [authGuard], data: { roles: ['Admin','Manager'] } },
      {
        path: 'audit-logs',
        component: AuditLogComponent,
        canActivate: [authGuard],
        data: { roles: ['Admin', 'Manager'] }
      },
    ]
  },
  { path: '**', redirectTo: 'login' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
