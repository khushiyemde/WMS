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
                 <button mat-raised-button color="primary"
                  (click)="checkIn()"
                  [disabled]="!!todayRecord">
                  Check In
                  </button>
                  <button mat-raised-button color="accent"
                  (click)="checkOut()"
                  [disabled]="!todayRecord||!!todayRecord?.checkOut">
                  Check Out
                  </button>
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