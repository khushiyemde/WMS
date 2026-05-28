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