import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Department, CreateDepartment, UpdateDepartment } from '../models/department.model';

@Injectable({ providedIn: 'root' })
export class DepartmentService {
  private api = `${environment.apiUrl}/Department`;
  constructor(private http: HttpClient) {}
  getAll(): Observable<Department[]> { return this.http.get<Department[]>(this.api); }
  getById(id: number): Observable<Department> { return this.http.get<Department>(`${this.api}/${id}`); }
  create(dto: CreateDepartment): Observable<Department> { return this.http.post<Department>(this.api, dto); }
  update(id: number, dto: UpdateDepartment): Observable<Department> { return this.http.put<Department>(`${this.api}/${id}`, dto); }
  delete(id: number): Observable<any> { return this.http.delete(`${this.api}/${id}`); }
}