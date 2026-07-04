import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { LeaveType } from '../models';

@Injectable({ providedIn: 'root' })
export class LeaveTypeService {
  private readonly baseUrl = `${environment.apiBaseUrl}/leavetypes`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<LeaveType[]> {
    return this.http.get<LeaveType[]>(this.baseUrl);
  }

  create(leaveType: Omit<LeaveType, 'id'>): Observable<LeaveType> {
    return this.http.post<LeaveType>(this.baseUrl, leaveType);
  }

  update(id: number, leaveType: Omit<LeaveType, 'id'>): Observable<LeaveType> {
    return this.http.put<LeaveType>(`${this.baseUrl}/${id}`, leaveType);
  }
}
