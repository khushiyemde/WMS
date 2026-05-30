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
  :host {
    height: 100%;
    display: block;
    background: #1b263b;
  }

  .logo {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 24px 16px;

    color: #f5e6ca;

    font-size: 1.2rem;
    font-weight: 700;

    border-bottom: 1px solid rgba(245,230,202,0.15);
  }

  mat-nav-list mat-icon,
  .logo mat-icon {
    color: #f5e6ca !important;
  }

  ::ng-deep .mat-mdc-list-item,
  ::ng-deep .mdc-list-item__primary-text {
    color: #f5e6ca !important;
  }


  mat-nav-list a {
    margin: 3px 10px;
    border-radius: 10px;
    transition: all 0.2s ease;
  }

  mat-nav-list a:hover {
    background: rgba(245,230,202,0.12) !important;
  }

  mat-nav-list a.active-link {
    background: rgba(245,230,202,0.18) !important;

    border-left: 3px solid #f5e6ca;
  }

  mat-divider {
    border-color: rgba(245,230,202,0.12) !important;
    margin: 8px 0;
  }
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

          <a mat-list-item routerLink="/audit-logs" routerLinkActive="active-link">
            <mat-icon matListItemIcon>history</mat-icon>
            <span matListItemTitle>Audit Logs</span>
          </a>

          <a mat-list-item routerLink="/reports" routerLinkActive="active-link">
            <mat-icon matListItemIcon>assessment</mat-icon>
            <span matListItemTitle>Reports</span>
          </a>

        </ng-container>
        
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