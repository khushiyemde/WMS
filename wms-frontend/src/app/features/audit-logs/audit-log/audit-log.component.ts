import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';

import {
  AuditLog,
  AuditLogService
} from '../../../core/services/audit-log.service';

@Component({
  selector: 'app-audit-log',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule
  ],
  templateUrl: './audit-log.component.html',
  styleUrl: './audit-log.component.scss'
})
export class AuditLogComponent implements OnInit {

  logs: AuditLog[] = [];

  allLogs: AuditLog[] = [];

  selectedEntity: string = '';

  displayedColumns = [
    'createdOn',
    'entityName',
    'action',
    'recordId',
    'createdBy'
  ];

  constructor(
    private auditLogService: AuditLogService
  ) {}

  ngOnInit(): void {
    this.auditLogService.getAuditLogs()
      .subscribe({
       next: (data) => {

  this.allLogs = data.sort(
          (a, b) =>
            new Date(b.createdOn).getTime() -
            new Date(a.createdOn).getTime()
        );

        this.logs = [...this.allLogs];
      },
        error: (err) => {
          console.error(err);
        }
      });
  }

  filterEntity(entity: string): void {

  this.selectedEntity = entity;

  if (!entity) {
    this.logs = [...this.allLogs];
    return;
  }

  this.logs = this.allLogs.filter(
    x => x.entityName === entity
  );
  }
}