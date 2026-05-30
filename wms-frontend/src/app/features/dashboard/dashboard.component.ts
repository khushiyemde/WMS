import { Component, OnInit } from '@angular/core';
import { NgIf, NgFor } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { DashboardService } from '../../core/services/dashboard.service';
import { AnnouncementService } from '../../core/services/announcement.service';
import {
  ChartConfiguration,
  ChartOptions
} from 'chart.js';
import { NgChartsModule } from 'ng2-charts';


@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
  NgIf,
  NgFor,
  MatCardModule,
  MatIconModule,
  MatListModule,
  MatProgressBarModule,
  NgChartsModule
],
styles: [`
    h1 { font-size:1.8rem;font-weight:700;color:#1a237e;margin-bottom:24px }
    .grid {
      display:grid;
      grid-template-columns:repeat(6,1fr);
      gap:12px;
      margin-bottom:20px;
    }
    
   .kpi {
      display:flex;
      align-items:center;
      gap:12px;
      padding:12px 16px !important;
      min-height:80px;
      border-radius:12px !important;
      color:white;
    }

    .kpi mat-icon {
      font-size:1.8rem;
      width:1.8rem;
      height:1.8rem;
    }

    .val {
      font-size:1.4rem;
      font-weight:700;
      line-height:1;
    }

    .lbl {
      font-size:.75rem;
    }
    .lbl { font-size:.8rem;opacity:.85;margin-top:4px }
    .blue{background:#1565c0} .green{background:#2e7d32} .orange{background:#e65100}
    .purple{background:#6a1b9a} .teal{background:#00695c} .red{background:#c62828}
    .card { margin-bottom:20px;border-radius:12px!important }
    .card mat-card-title { display:flex;align-items:center;gap:8px }
    .dept { display:flex;align-items:center;gap:12px;margin-bottom:12px }
    .dname { min-width:120px;font-weight:500 }
    .dcount {
      min-width:60px;
      text-align:right;
      font-size:.85rem;
      color:#555
    }
    .dashboard-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 16px;
      margin-top: 16px;
    }

    .compact-list {
      max-height:180px;
      overflow-y:auto;
    }

    .short-card {
      height: 260px;
    }

    .short-card mat-card-content {
      max-height: 180px;
      overflow-y: auto;
    }

    .leave-grid {
      display: grid;
      grid-template-columns: repeat(4, 1fr);
      gap: 25px;
    }

    .leave-grid .kpi {
      justify-content: center;
      text-align: center;
      min-height: 80px;
    }

    .activity-title {
      color: #1e3a5f !important;
      font-weight: 600 !important;
    }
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
    <div class="dashboard-grid">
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
    <mat-card class="card" *ngIf="leaveSummary">
  <mat-card-header>
    <mat-card-title>
      <mat-icon>event_note</mat-icon>
      Leave Summary
    </mat-card-title>
  </mat-card-header>

  <mat-card-content>
    <div class="leave-grid">
      <mat-card class="kpi orange">
        <div>
          <div class="val">{{leaveSummary.pendingLeaves}}</div>
          <div class="lbl">Pending</div>
        </div>
      </mat-card>

      <mat-card class="kpi green">
        <div>
          <div class="val">{{leaveSummary.approvedLeaves}}</div>
          <div class="lbl">Approved</div>
        </div>
      </mat-card>

      <mat-card class="kpi red">
        <div>
          <div class="val">{{leaveSummary.rejectedLeaves}}</div>
          <div class="lbl">Rejected</div>
        </div>
      </mat-card>

      <mat-card class="kpi purple">
        <div>
          <div class="val">{{leaveSummary.cancelledLeaves}}</div>
          <div class="lbl">Cancelled</div>
        </div>
      </mat-card>
    </div>
  </mat-card-content>
</mat-card>

<mat-card class="card short-card" *ngIf="recentActivity.length">
  <mat-card-header>
    <mat-card-title>
      <mat-icon>history</mat-icon>
      Recent Activity
    </mat-card-title>
  </mat-card-header>

  <mat-card-content class="compact-list">fv
    <mat-list>
      <mat-list-item *ngFor="let r of recentActivity">
        <div matListItemTitle class="activity-title">
          {{r.entityName}} - {{r.action}}
        </div>

        <div matListItemLine>
          {{r.createdOn}}
        </div>
      </mat-list-item>
    </mat-list>
  </mat-card-content>
</mat-card>

<mat-card class="card short-card" *ngIf="recentActivity.length">
  <mat-card-header>
    <mat-card-title>
      <mat-icon>bar_chart</mat-icon>
      Attendance Trend (7 Days)
    </mat-card-title>
  </mat-card-header>

  <mat-card-content class="compact-list">

    <div *ngFor="let a of attendanceChart" class="dept">

      <span class="dname">{{a.date}}</span>

      <mat-progress-bar
        mode="determinate"
        [value]="(a.present/(stats?.totalEmployees||1))*100"
        style="flex:1">
      </mat-progress-bar>

      <span class="dcount">
        {{a.present}} Present
      </span>

    </div>

  </mat-card-content>
</mat-card>
</div>
  `
})
export class DashboardComponent implements OnInit {
   stats: any;

  deptHeadcount: any[] = [];

  announcements: any[] = [];

  attendanceChart: any[] = [];

  leaveSummary: any;

  monthlyTrend: any[] = [];

  recentActivity: any[] = [];
  constructor(private dash: DashboardService, private ann: AnnouncementService) {}
  ngOnInit() {

  this.dash.getStats().subscribe({
    next: s => this.stats = s,
    error: () => {}
  });

  this.dash.getDepartmentHeadcount().subscribe({
    next: d => this.deptHeadcount = d,
    error: () => {}
  });

  this.ann.getAll().subscribe({
    next: a => this.announcements = a,
    error: () => {}
  });

  this.dash.getAttendanceChart().subscribe({
    next: d => this.attendanceChart = d,
    error: () => {}
  });

  this.dash.getLeaveSummary().subscribe({
    next: d => this.leaveSummary = d,
    error: () => {}
  });

  this.dash.getMonthlyTrend().subscribe({
    next: d => this.monthlyTrend = d,
    error: () => {}
  });

  this.dash.getRecentActivity().subscribe({
    next: d => this.recentActivity = d,
    error: () => {}
  });

}
}