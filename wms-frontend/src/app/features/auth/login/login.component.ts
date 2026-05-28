import { Component } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NgIf } from '@angular/common';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    NgIf,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],

  styles: [`
    .wrap {
      height: 100vh;

      display: flex;
      align-items: center;
      justify-content: center;

      background:
        radial-gradient(circle at top left,
          rgba(245,230,202,0.08),
          transparent 25%),

        radial-gradient(circle at bottom right,
          rgba(245,230,202,0.05),
          transparent 25%),

        linear-gradient(
          135deg,
          #0d1b2a 0%,
          #1b263b 45%,
          #415a77 100%
        );

      overflow: hidden;
    }

    mat-card {
      width: 430px;

      padding: 42px;

      border-radius: 28px !important;

      background:
        rgba(255,255,255,0.05) !important;

      backdrop-filter: blur(24px) !important;
      -webkit-backdrop-filter: blur(24px) !important;

      border:
        1px solid rgba(245,230,202,0.10) !important;

      box-shadow:
        0 20px 60px rgba(0,0,0,0.45),
        inset 0 1px 1px rgba(255,255,255,0.05);
    }

    .title {
      display: flex;
      align-items: center;
      gap: 12px;

      color: #f5e6ca;

      font-size: 1.7rem;
      font-weight: 700;

      line-height: 1.2;

      margin-bottom: 8px;
    }

    .title mat-icon {
      color: #f5e6ca !important;

      font-size: 30px;

      width: 30px;
      height: 30px;
    }

    .subtitle {
      color: rgba(245,230,202,0.72);

      font-size: 0.95rem;

      margin-bottom: 28px;
    }

    .fw {
      width: 100%;

      margin-bottom: 18px;
    }

    /* FORM FIELD */

    ::ng-deep .mat-mdc-form-field-flex {
      background: transparent !important;
    }

    ::ng-deep .mat-mdc-text-field-wrapper {
      background:
        rgba(255,255,255,0.03) !important;

      border-radius: 16px !important;

      transition: all 0.25s ease;

      border:
        1px solid rgba(245,230,202,0.10);
    }

    ::ng-deep .mat-mdc-text-field-wrapper:hover {
      border-color:
        rgba(245,230,202,0.28);
    }

    ::ng-deep .mdc-text-field--focused
    .mat-mdc-text-field-wrapper {
      border-color: #f5e6ca !important;

      box-shadow:
        0 0 0 3px rgba(245,230,202,0.12);
    }

    /* REMOVE ALL WHITE BACKGROUNDS */

    ::ng-deep .mdc-text-field {
      background: transparent !important;
    }

    ::ng-deep .mat-mdc-form-field-focus-overlay {
      background: transparent !important;
    }

    ::ng-deep .mat-mdc-form-field-infix {
      background: transparent !important;
    }

    ::ng-deep input {
      background: transparent !important;
    }

    ::ng-deep .mat-mdc-input-element {
      background: transparent !important;

      color: #f5e6ca !important;

      caret-color: #f5e6ca !important;

      font-size: 1rem;
    }

    /* CHROME AUTOFILL FIX */

    input:-webkit-autofill,
    input:-webkit-autofill:hover,
    input:-webkit-autofill:focus,
    input:-webkit-autofill:active {

      -webkit-box-shadow:
        0 0 0 1000px transparent inset !important;

      box-shadow:
        0 0 0 1000px transparent inset !important;

      -webkit-text-fill-color:
        #f5e6ca !important;

      transition:
        background-color 99999s ease-in-out 0s;

      background-color:
        transparent !important;
    }

    /* LABEL */

    ::ng-deep .mdc-floating-label {
      color:
        rgba(245,230,202,0.72) !important;
    }

    /* ICONS */

    ::ng-deep .mat-icon {
      color: #e8d5b5 !important;
    }

    /* OUTLINE */

    ::ng-deep .mdc-notched-outline__leading,
    ::ng-deep .mdc-notched-outline__notch,
    ::ng-deep .mdc-notched-outline__trailing {
      border-color:
        rgba(245,230,202,0.12) !important;
    }

    /* BUTTON */

    .btn {
      width: 100%;

      height: 54px;

      margin-top: 10px;

      border-radius: 14px !important;

      background:
        linear-gradient(
          135deg,
          #d6c2a1 0%,
          #f5e6ca 100%
        ) !important;

      color: #1b263b !important;

      font-size: 1rem;
      font-weight: 700;

      letter-spacing: 0.4px;

      box-shadow:
        0 10px 28px rgba(245,230,202,0.25);

      transition:
        all 0.25s ease;
    }

    .btn:hover {
      transform: translateY(-2px);

      box-shadow:
        0 14px 34px rgba(245,230,202,0.35);
    }

    .err {
      color: #ffb4a9;

      text-align: center;

      margin-bottom: 12px;

      font-size: 0.85rem;
    }
  `],

  template: `
    <div class="wrap">

      <mat-card>

        <div class="title">
          <mat-icon>business</mat-icon>
          Workforce Management System
        </div>

        <div class="subtitle">
          Sign in to your account
        </div>

        <form
          [formGroup]="form"
          (ngSubmit)="login()">

          <mat-form-field
            appearance="outline"
            class="fw">

            <mat-label>Username</mat-label>

            <mat-icon matPrefix>
              person
            </mat-icon>

            <input
              matInput
              autocomplete="off"
              formControlName="username">
          </mat-form-field>

          <mat-form-field
            appearance="outline"
            class="fw">

            <mat-label>Password</mat-label>

            <mat-icon matPrefix>
              lock
            </mat-icon>

            <input
              matInput
              autocomplete="new-password"
              [type]="hide ? 'password' : 'text'"
              formControlName="password">

            <button
              mat-icon-button
              matSuffix
              type="button"
              (click)="hide = !hide">

              <mat-icon>
                {{ hide ? 'visibility_off' : 'visibility' }}
              </mat-icon>

            </button>
          </mat-form-field>

          <div
            *ngIf="error"
            class="err">

            {{ error }}

          </div>

          <button
            mat-raised-button
            class="btn"
            type="submit"
            [disabled]="loading">

            <mat-spinner
              diameter="20"
              *ngIf="loading"
              style="display:inline-block">
            </mat-spinner>

            <span *ngIf="!loading">
              Sign In
            </span>

          </button>

        </form>

      </mat-card>

    </div>
  `
})

export class LoginComponent {

  form = this.fb.group({
    username: ['', Validators.required],
    password: ['', Validators.required]
  });

  loading = false;

  error = '';

  hide = true;

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  ) {

    if (this.auth.isLoggedIn()) {
      this.router.navigate(['/dashboard']);
    }
  }

  login() {

    if (this.form.invalid) return;

    this.loading = true;

    this.error = '';

    this.auth.login(this.form.value as any).subscribe({

      next: () => {
        this.router.navigate(['/dashboard']);
      },

      error: (e) => {

        this.error =
          e.error?.message || 'Login failed';

        this.loading = false;
      }
    });
  }
}