import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';

import { environment } from '../../../environments/environment';
import { AuthService } from '../../core/services/auth.service';

import { EmployeeService } from '../../core/services/employee.service';
import { Employee } from '../../core/models/employee.model';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatSelectModule,
    MatFormFieldModule
  ],
  templateUrl: './reports.component.html',
  styleUrls: ['./reports.component.scss']
})
export class ReportsComponent implements OnInit {

  private api = `${environment.apiUrl}/Report`;

  employees: Employee[] = [];

  selectedEmployeeId = 0;

  constructor(
    private http: HttpClient,
    private auth: AuthService,
    private employeeService: EmployeeService
  ) {}

  ngOnInit(): void {

    this.employeeService.getAll()
      .subscribe({
        next: (data) => {

          this.employees = data;

          if (data.length > 0) {
            this.selectedEmployeeId = data[0].employeeId;
          }
        },
        error: (err) => console.error(err)
      });

  }

  downloadEmployeeReport(): void {

    this.http.get(
      `${this.api}/employee?departmentId=2`,
      { responseType: 'blob' }
    )
    .subscribe(blob => {
      this.download(blob, 'EmployeeReport.pdf');
    });

  }

  downloadAttendanceReport(): void {

    const empId = this.selectedEmployeeId;

    this.http.get(
      `${this.api}/attendance?empId=${empId}&from=2026-06-01T00:00:00&to=2026-06-30T23:59:59`,
      { responseType: 'blob' }
    )
    .subscribe(blob => {
      this.download(blob, 'AttendanceReport.pdf');
    });

  }

  downloadLeaveReport(): void {

    const empId = this.selectedEmployeeId;

    this.http.get(
      `${this.api}/leave?empId=${empId}&from=2026-06-01T00:00:00&to=2026-06-30T23:59:59`,
      { responseType: 'blob' }
    )
    .subscribe(blob => {
      this.download(blob, 'LeaveReport.pdf');
    });

  }

  private download(blob: Blob, fileName: string): void {

    const url = window.URL.createObjectURL(blob);

    const a = document.createElement('a');

    a.href = url;
    a.download = fileName;

    a.click();

    window.URL.revokeObjectURL(url);
  }
}