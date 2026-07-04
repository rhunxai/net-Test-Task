import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { CreateLeaveRequest, LeaveRequest, LeaveStatus } from '../models';

export interface LeaveRequestFilter {
  employeeId?: number;
  status?: LeaveStatus;
  leaveTypeId?: number;
  from?: string;
  to?: string;
}

@Injectable({ providedIn: 'root' })
export class LeaveRequestService {
  private readonly baseUrl = `${environment.apiBaseUrl}/leaverequests`;

  constructor(private http: HttpClient) {}

  getAll(filter: LeaveRequestFilter = {}): Observable<LeaveRequest[]> {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(filter)) {
      if (value !== undefined && value !== null && value !== '') {
        params = params.set(key, value as string);
      }
    }
    return this.http.get<LeaveRequest[]>(this.baseUrl, { params });
  }

  create(dto: CreateLeaveRequest): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(this.baseUrl, dto);
  }

  review(id: number, approve: boolean, rejectionComment?: string): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${this.baseUrl}/${id}/review`, { approve, rejectionComment });
  }

  bulkReview(ids: number[], approve: boolean, rejectionComment?: string): Observable<LeaveRequest[]> {
    return this.http.post<LeaveRequest[]>(`${this.baseUrl}/bulk-review`, {
      leaveRequestIds: ids,
      approve,
      rejectionComment
    });
  }

  cancel(id: number): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${this.baseUrl}/${id}/cancel`, {});
  }

  exportUrl(filter: LeaveRequestFilter = {}): string {
    const params = new HttpParams({ fromObject: filter as Record<string, string> });
    const query = params.toString();
    return `${this.baseUrl}/export${query ? '?' + query : ''}`;
  }
}
