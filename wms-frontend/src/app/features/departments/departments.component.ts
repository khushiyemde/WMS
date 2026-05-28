import { Component, OnInit, ViewChild } from '@angular/core';
import { NgFor, NgIf } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { DepartmentService } from '../../core/services/department.service';

@Component({
  selector: 'app-departments',
  standalone: true,
  imports: [NgFor, NgIf, ReactiveFormsModule, MatCardModule, MatButtonModule,
    MatIconModule, MatFormFieldModule, MatInputModule, MatDialogModule, MatSnackBarModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin:0}
    .hdr{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
    .grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(280px,1fr));gap:16px}
    .fw{width:100%;margin-bottom:12px}
  `],
  template: `
    <div class="hdr"><h1>Departments</h1>
      <button mat-raised-button color="primary" (click)="openForm()"><mat-icon>add</mat-icon> Add</button>
    </div>
    <div class="grid">
      <mat-card *ngFor="let d of depts" style="border-radius:12px">
        <mat-card-header>
          <mat-icon mat-card-avatar color="primary">apartment</mat-icon>
          <mat-card-title>{{d.departmentName}}</mat-card-title>
          <mat-card-subtitle>{{d.description}}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-actions>
          <button mat-icon-button color="primary" (click)="openForm(d)"><mat-icon>edit</mat-icon></button>
          <button mat-icon-button color="warn" (click)="delete(d)"><mat-icon>delete</mat-icon></button>
        </mat-card-actions>
      </mat-card>
    </div>
    <ng-template #dlg>
      <h2 mat-dialog-title>{{editing?'Edit':'Add'}} Department</h2>
      <mat-dialog-content [formGroup]="form" style="padding-top:8px">
        <mat-form-field appearance="outline" class="fw"><mat-label>Name</mat-label><input matInput formControlName="departmentName"></mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>Description</mat-label><textarea matInput formControlName="description" rows="3"></textarea></mat-form-field>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancel</button>
        <button mat-raised-button color="primary" (click)="save()">Save</button>
      </mat-dialog-actions>
    </ng-template>
  `
})
export class DepartmentsComponent implements OnInit {
  @ViewChild('dlg') dlg: any;
  depts: any[] = []; editing = false; editId = 0;
  form = this.fb.group({ departmentName: ['', Validators.required], description: [''] });
  constructor(private svc: DepartmentService, private dialog: MatDialog, private snack: MatSnackBar, private fb: FormBuilder) {}
  ngOnInit() { this.load(); }
  load() { this.svc.getAll().subscribe(d => this.depts = d); }
  openForm(d?: any) {
    this.editing = !!d; this.editId = d?.departmentId ?? 0;
    d ? this.form.patchValue(d) : this.form.reset();
    this.dialog.open(this.dlg, {width:'400px'});
  }
  save() {
    if (this.form.invalid) return;
    const obs = this.editing ? this.svc.update(this.editId, this.form.value as any) : this.svc.create(this.form.value as any);
    obs.subscribe({ next: () => { this.snack.open('Saved!','OK',{duration:2000}); this.dialog.closeAll(); this.load(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  delete(d: any) {
    if (!confirm(`Delete ${d.departmentName}?`)) return;
    this.svc.delete(d.departmentId).subscribe({ next: () => { this.snack.open('Deleted','OK',{duration:2000}); this.load(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
}