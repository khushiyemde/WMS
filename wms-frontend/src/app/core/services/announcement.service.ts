import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Announcement, CreateAnnouncement } from '../models/announcement.model';

@Injectable({ providedIn: 'root' })
export class AnnouncementService {
  private api = `${environment.apiUrl}/Announcement`;
  constructor(private http: HttpClient) {}
  getAll(): Observable<Announcement[]> { return this.http.get<Announcement[]>(this.api); }
  create(dto: CreateAnnouncement): Observable<Announcement> { return this.http.post<Announcement>(this.api, dto); }
  delete(id: number): Observable<any> { return this.http.delete(`${this.api}/${id}`); }
}