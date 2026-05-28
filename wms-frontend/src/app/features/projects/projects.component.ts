import { Component, OnInit, ViewChild } from '@angular/core';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { ProjectService } from '../../core/services/project.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe, ReactiveFormsModule, MatCardModule, MatButtonModule,
    MatIconModule, MatFormFieldModule, MatInputModule, MatDatepickerModule,
    MatNativeDateModule, MatDialogModule, MatSnackBarModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin:0}
    .hdr{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
    .grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(300px,1fr));gap:16px}
    .fw{width:100%;margin-bottom:8px}
  `],
  template: `
    <div class="hdr"><h1>Projects</h1>
      <button mat-raised-button color="primary" *ngIf="isManager" (click)="openForm()"><mat-icon>add</mat-icon> New Project</button>
    </div>
    <div class="grid">
      <mat-card *ngFor="let p of projects" style="border-radius:12px">
        <mat-card-header>
          <mat-icon mat-card-avatar>work</mat-icon>
          <mat-card-title>{{p.projectName}}</mat-card-title>
          <mat-card-subtitle>{{p.clientName||'No Client'}} â€” {{p.status}}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p *ngIf="p.startDate" style="font-size:.9rem;color:#555;margin-top:8px"><strong>Start:</strong> {{p.startDate|date}}</p>
          <p *ngIf="p.endDate" style="font-size:.9rem;color:#555"><strong>End:</strong> {{p.endDate|date}}</p>
        </mat-card-content>
        <mat-card-actions>
          <button mat-icon-button color="warn" *ngIf="isAdmin" (click)="delete(p)"><mat-icon>delete</mat-icon></button>
        </mat-card-actions>
      </mat-card>
    </div>
    <ng-template #dlg>
      <h2 mat-dialog-title>New Project</h2>
      <mat-dialog-content [formGroup]="form" style="padding-top:8px;min-width:360px">
        <mat-form-field appearance="outline" class="fw"><mat-label>Project Name</mat-label><input matInput formControlName="projectName"></mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>Start Date</mat-label><input matInput [matDatepicker]="sp" formControlName="startDate"><mat-datepicker-toggle matSuffix [for]="sp"></mat-datepicker-toggle><mat-datepicker #sp></mat-datepicker></mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>End Date</mat-label><input matInput [matDatepicker]="ep" formControlName="endDate"><mat-datepicker-toggle matSuffix [for]="ep"></mat-datepicker-toggle><mat-datepicker #ep></mat-datepicker></mat-form-field>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancel</button>
        <button mat-raised-button color="primary" (click)="save()">Create</button>
      </mat-dialog-actions>
    </ng-template>
  `
})
export class ProjectsComponent implements OnInit {
  @ViewChild('dlg') dlg: any;
  projects: any[] = [];
  form = this.fb.group({ projectName:['',Validators.required], startDate:[null], endDate:[null] });
  constructor(private svc: ProjectService, private auth: AuthService, private dialog: MatDialog, private snack: MatSnackBar, private fb: FormBuilder) {}
  get isAdmin() { return this.auth.isAdmin(); }
  get isManager() { return this.auth.isAdmin() || this.auth.isManager(); }
  ngOnInit() { this.svc.getAll().subscribe(p => this.projects = p); }
  openForm() { this.form.reset(); this.dialog.open(this.dlg, {width:'400px'}); }
  save() {
    if (this.form.invalid) return;
    this.svc.create(this.form.value as any).subscribe({ next: () => { this.snack.open('Created!','OK',{duration:2000}); this.dialog.closeAll(); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  delete(p: any) {
    if (!confirm(`Delete ${p.projectName}?`)) return;
    this.svc.delete(p.projectId).subscribe({ next: () => { this.snack.open('Deleted','OK',{duration:2000}); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
}