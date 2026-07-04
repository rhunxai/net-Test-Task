import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { LeaveBalance, Settlement } from '../models';

@Injectable({ providedIn: 'root' })
export class LeaveBalanceService {
  private readonly baseUrl = `${environment.apiBaseUrl}/leavebalances`;
  private readonly settlementsUrl = `${environment.apiBaseUrl}/settlements`;

  constructor(private http: HttpClient) {}

  getForEmployee(employeeId: number, year?: number): Observable<LeaveBalance[]> {
    let params = new HttpParams().set('employeeId', employeeId);
    if (year) {
      params = params.set('year', year);
    }
    return this.http.get<LeaveBalance[]>(this.baseUrl, { params });
  }

  getSettlements(employeeId?: number): Observable<Settlement[]> {
    let params = new HttpParams();
    if (employeeId) {
      params = params.set('employeeId', employeeId);
    }
    return this.http.get<Settlement[]>(this.settlementsUrl, { params });
  }

  createSettlement(settlement: {
    employeeId: number;
    leaveTypeId: number;
    adjustmentDays: number;
    reason: string;
  }): Observable<Settlement> {
    return this.http.post<Settlement>(this.settlementsUrl, settlement);
  }
}
