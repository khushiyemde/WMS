import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Project, CreateProject, AssignEmployee } from '../models/project.model';

@Injectable({ providedIn: 'root' })
export class ProjectService {
  private api = `${environment.apiUrl}/Project`;
  constructor(private http: HttpClient) {}
  getAll(): Observable<Project[]> { return this.http.get<Project[]>(this.api); }
  getById(id: number): Observable<Project> { return this.http.get<Project>(`${this.api}/${id}`); }
  getAssignedEmployees(id: number): Observable<any[]> { return this.http.get<any[]>(`${this.api}/${id}/employees`); }
  create(dto: CreateProject): Observable<Project> { return this.http.post<Project>(this.api, dto); }
  assign(dto: AssignEmployee): Observable<any> { return this.http.post(`${this.api}/assign`, dto); }
  delete(id: number): Observable<any> { return this.http.delete(`${this.api}/${id}`); }
}