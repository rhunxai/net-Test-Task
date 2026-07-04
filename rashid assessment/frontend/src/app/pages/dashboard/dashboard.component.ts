import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { SelectModule } from 'primeng/select';
import { DatePickerModule } from 'primeng/datepicker';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { MessageService } from 'primeng/api';

import { LeaveRequest, LeaveBalance, LeaveType, LeaveStatus } from '../../models';
import { LeaveRequestService } from '../../services/leave-request.service';
import { LeaveBalanceService } from '../../services/leave-balance.service';
import { LeaveTypeService } from '../../services/leave-type.service';
import { CurrentEmployeeService } from '../../services/current-employee.service';
import { LeaveBalanceWidgetComponent } from '../../shared/leave-balance-widget.component';
import { toIsoDate } from '../../date-utils';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TableModule,
    SelectModule,
    DatePickerModule,
    ButtonModule,
    TagModule,
    LeaveBalanceWidgetComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  requests: LeaveRequest[] = [];
  balances: LeaveBalance[] = [];
  leaveTypes: LeaveType[] = [];

  statusOptions: { label: string; value: LeaveStatus | null }[] = [
    { label: 'All statuses', value: null },
    { label: 'Pending', value: 'Pending' },
    { label: 'Approved', value: 'Approved' },
    { label: 'Rejected', value: 'Rejected' },
    { label: 'Cancelled', value: 'Cancelled' }
  ];

  filterStatus: LeaveStatus | null = null;
  filterLeaveTypeId: number | null = null;
  filterFrom: Date | null = null;
  filterTo: Date | null = null;

  constructor(
    private leaveRequestService: LeaveRequestService,
    private leaveBalanceService: LeaveBalanceService,
    private leaveTypeService: LeaveTypeService,
    private messageService: MessageService,
    public currentEmployee: CurrentEmployeeService
  ) {}

  ngOnInit(): void {
    this.leaveTypeService.getAll().subscribe((types) => (this.leaveTypes = types));
    this.loadBalances();
    this.loadRequests();
  }

  loadBalances(): void {
    this.leaveBalanceService.getForEmployee(this.currentEmployee.employeeId()).subscribe((balances) => {
      this.balances = balances;
    });
  }

  loadRequests(): void {
    this.leaveRequestService
      .getAll({
        employeeId: this.currentEmployee.employeeId(),
        status: this.filterStatus ?? undefined,
        leaveTypeId: this.filterLeaveTypeId ?? undefined,
        from: this.toIsoDate(this.filterFrom),
        to: this.toIsoDate(this.filterTo)
      })
      .subscribe((requests) => (this.requests = requests));
  }

  cancel(request: LeaveRequest): void {
    this.leaveRequestService.cancel(request.id).subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: 'Cancelled', detail: 'Leave request cancelled.' });
        this.loadRequests();
        this.loadBalances();
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'Could not cancel', detail: err.error?.message ?? 'Something went wrong.' });
      }
    });
  }

  canCancel(request: LeaveRequest): boolean {
    return request.status === 'Pending' || request.status === 'Approved';
  }

  exportCsv(): void {
    const url = this.leaveRequestService.exportUrl({ employeeId: this.currentEmployee.employeeId() });
    window.open(url, '_blank');
  }

  statusSeverity(status: LeaveStatus): 'success' | 'warn' | 'danger' | 'secondary' {
    switch (status) {
      case 'Approved':
        return 'success';
      case 'Pending':
        return 'warn';
      case 'Rejected':
        return 'danger';
      default:
        return 'secondary';
    }
  }

  get totalRemainingDays(): number {
    return this.balances.reduce((sum, b) => sum + b.remainingDays, 0);
  }

  private toIsoDate(date: Date | null): string | undefined {
    return date ? toIsoDate(date) : undefined;
  }
}
