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
  styles: [`mat-toolbar {
    background: #1b263b !important; color: #e0e1dd !important;
    border-bottom: 1px solid rgba(119,141,169,0.2);
    box-shadow: 0 2px 8px rgba(13,27,42,0.4);
  }
  .spacer { flex: 1 1 auto; }
  .user-chip {
    display: flex; align-items: center; gap: 8px;
    background: rgba(65,90,119,0.4); padding: 4px 12px;
    border-radius: 20px; font-size: .85rem; color: #e0e1dd; margin-right: 8px;
  }
  .user-chip mat-icon { font-size: 1.1rem; width: 1.1rem; height: 1.1rem; color: #778da9; }
  button[mat-icon-button] { color: #778da9 !important; }`],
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