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