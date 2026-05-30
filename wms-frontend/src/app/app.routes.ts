import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login.component')
        .then(m => m.LoginComponent)
  },

  {
    path: '',
    loadComponent: () =>
      import('./layout/main-layout/main-layout.component')
        .then(m => m.MainLayoutComponent),

    canActivate: [authGuard],

    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },

      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/dashboard/dashboard.component')
            .then(m => m.DashboardComponent)
      },

      {
        path: 'employees',
        loadComponent: () =>
          import('./features/employees/employees.component')
            .then(m => m.EmployeesComponent),
        canActivate: [authGuard],
        data: { roles: ['Admin', 'Manager'] }
      },

      {
        path: 'departments',
        loadComponent: () =>
          import('./features/departments/departments.component')
            .then(m => m.DepartmentsComponent),
        canActivate: [authGuard],
        data: { roles: ['Admin'] }
      },

      {
        path: 'attendance',
        loadComponent: () =>
          import('./features/attendance/attendance.component')
            .then(m => m.AttendanceComponent)
      },

      {
        path: 'leave',
        loadComponent: () =>
          import('./features/leave/leave.component')
            .then(m => m.LeaveComponent)
      },

      {
        path: 'projects',
        loadComponent: () =>
          import('./features/projects/projects.component')
            .then(m => m.ProjectsComponent)
      },

      {
        path: 'announcements',
        loadComponent: () =>
          import('./features/announcements/announcements.component')
            .then(m => m.AnnouncementsComponent)
      },

      {
        path: 'reports',
        loadComponent: () =>
          import('./features/reports/reports.component')
            .then(m => m.ReportsComponent),
        canActivate: [authGuard],
        data: { roles: ['Admin', 'Manager'] }
      },

      {
        path: 'audit-logs',
        loadComponent: () =>
          import('./features/audit-logs/audit-log/audit-log.component')
            .then(m => m.AuditLogComponent),
        canActivate: [authGuard],
        data: { roles: ['Admin', 'Manager'] }
      }
    ]
  },

  {
    path: '**',
    redirectTo: 'login'
  }
];