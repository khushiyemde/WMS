import { Component, OnInit, ViewChild } from '@angular/core';
import { NgFor, NgIf, DatePipe } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { AnnouncementService } from '../../core/services/announcement.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-announcements',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe, ReactiveFormsModule, MatCardModule, MatButtonModule,
    MatIconModule, MatFormFieldModule, MatInputModule, MatDialogModule, MatSnackBarModule],
  styles: [`
    h1{font-size:1.8rem;font-weight:700;color:#1a237e;margin:0}
    .hdr{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}
    .list{display:flex;flex-direction:column;gap:16px;max-width:900px}
    .fw{width:100%;margin-bottom:8px}
  `],
  template: `
    <div class="hdr"><h1>Announcements</h1>
      <button mat-raised-button color="primary" *ngIf="isAdmin" (click)="openForm()"><mat-icon>add</mat-icon> New</button>
    </div>
    <div class="list">
      <mat-card *ngFor="let a of announcements" style="border-radius:12px">
        <mat-card-header>
          <mat-icon mat-card-avatar color="primary">campaign</mat-icon>
          <mat-card-title>{{a.title}}</mat-card-title>
          <mat-card-subtitle>{{a.createdOn | date:'medium'}}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content><p style="margin-top:8px">{{a.message}}</p></mat-card-content>
        <mat-card-actions *ngIf="isAdmin">
          <button mat-icon-button color="warn" (click)="delete(a)"><mat-icon>delete</mat-icon></button>
        </mat-card-actions>
      </mat-card>
      <mat-card *ngIf="!announcements.length" style="border-radius:12px">
        <mat-card-content><p style="text-align:center;color:#999;padding:20px">No announcements yet.</p></mat-card-content>
      </mat-card>
    </div>
    <ng-template #dlg>
      <h2 mat-dialog-title>New Announcement</h2>
      <mat-dialog-content [formGroup]="form" style="padding-top:8px;min-width:400px">
        <mat-form-field appearance="outline" class="fw"><mat-label>Title</mat-label><input matInput formControlName="title"></mat-form-field>
        <mat-form-field appearance="outline" class="fw"><mat-label>Message</mat-label><textarea matInput formControlName="message" rows="4"></textarea></mat-form-field>
      </mat-dialog-content>
      <mat-dialog-actions align="end">
        <button mat-button mat-dialog-close>Cancel</button>
        <button mat-raised-button color="primary" (click)="save()">Post</button>
      </mat-dialog-actions>
    </ng-template>
  `
})
export class AnnouncementsComponent implements OnInit {
  @ViewChild('dlg') dlg: any;
  announcements: any[] = [];
  form = this.fb.group({ title:['',Validators.required], message:['',Validators.required] });
  constructor(private svc: AnnouncementService, private auth: AuthService, private dialog: MatDialog, private snack: MatSnackBar, private fb: FormBuilder) {}
  get isAdmin() { return this.auth.isAdmin(); }
  ngOnInit() { this.svc.getAll().subscribe({ next: a => this.announcements = a, error: () => {} }); }
  openForm() { this.form.reset(); this.dialog.open(this.dlg, {width:'480px'}); }
  save() {
    if (this.form.invalid) return;
    this.svc.create(this.form.value as any).subscribe({ next: () => { this.snack.open('Posted!','OK',{duration:2000}); this.dialog.closeAll(); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
  delete(a: any) {
    if (!confirm('Delete?')) return;
    this.svc.delete(a.announcementId).subscribe({ next: () => { this.snack.open('Deleted','OK',{duration:2000}); this.ngOnInit(); }, error: e => this.snack.open(e.error?.message||'Error','OK',{duration:3000}) });
  }
}