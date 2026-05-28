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