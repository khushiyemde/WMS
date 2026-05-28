import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Employee, CreateEmployee, UpdateEmployee } from '../models/employee.model';

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private api = `${environment.apiUrl}/Employee`;
  constructor(private http: HttpClient) {}
  getAll(): Observable<Employee[]> { return this.http.get<Employee[]>(this.api); }
  getById(id: number): Observable<Employee> { return this.http.get<Employee>(`${this.api}/${id}`); }
  getByDepartment(deptId: number): Observable<Employee[]> { return this.http.get<Employee[]>(`${this.api}/department/${deptId}`); }
  getProjects(id: number): Observable<any[]> { return this.http.get<any[]>(`${this.api}/${id}/projects`); }
  create(dto: CreateEmployee): Observable<Employee> { return this.http.post<Employee>(this.api, dto); }
  update(id: number, dto: UpdateEmployee): Observable<Employee> { return this.http.put<Employee>(`${this.api}/${id}`, dto); }
  delete(id: number): Observable<any> { return this.http.delete(`${this.api}/${id}`); }
}