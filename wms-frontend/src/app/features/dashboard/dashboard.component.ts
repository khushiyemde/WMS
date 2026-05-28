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