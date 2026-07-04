import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SelectModule } from 'primeng/select';
import { DatePickerModule } from 'primeng/datepicker';
import { TextareaModule } from 'primeng/textarea';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';

import { LeaveType, LeaveBalance } from '../../models';
import { LeaveTypeService } from '../../services/leave-type.service';
import { LeaveBalanceService } from '../../services/leave-balance.service';
import { LeaveRequestService } from '../../services/leave-request.service';
import { CurrentEmployeeService } from '../../services/current-employee.service';
import { toIsoDate, fromIsoDate } from '../../date-utils';

const DRAFT_KEY = 'hr-leaves.apply-leave-draft';

interface Draft {
  leaveTypeId: number | null;
  startDate: string | null;
  endDate: string | null;
  reason: string;
}

@Component({
  selector: 'app-apply-leave',
  standalone: true,
  imports: [CommonModule, FormsModule, SelectModule, DatePickerModule, TextareaModule, ButtonModule],
  templateUrl: './apply-leave.component.html',
  styleUrl: './apply-leave.component.scss'
})
export class ApplyLeaveComponent implements OnInit {
  leaveTypes: LeaveType[] = [];
  balances: LeaveBalance[] = [];

  leaveTypeId: number | null = null;
  startDate: Date | null = null;
  endDate: Date | null = null;
  reason = '';

  submitting = false;

  constructor(
    private leaveTypeService: LeaveTypeService,
    private leaveBalanceService: LeaveBalanceService,
    private leaveRequestService: LeaveRequestService,
    private messageService: MessageService,
    public currentEmployee: CurrentEmployeeService
  ) {}

  ngOnInit(): void {
    this.leaveTypeService.getAll().subscribe((types) => (this.leaveTypes = types));
    this.leaveBalanceService.getForEmployee(this.currentEmployee.employeeId()).subscribe((balances) => {
      this.balances = balances;
    });
    this.restoreDraft();
  }

  get selectedBalance(): LeaveBalance | undefined {
    return this.balances.find((b) => b.leaveTypeId === this.leaveTypeId);
  }

  get estimatedDays(): number {
    if (!this.startDate || !this.endDate || this.endDate < this.startDate) return 0;

    let days = 0;
    const cursor = new Date(this.startDate);
    while (cursor <= this.endDate) {
      const day = cursor.getDay();
      if (day !== 0 && day !== 6) days++;
      cursor.setDate(cursor.getDate() + 1);
    }
    return days;
  }

  get lowBalanceWarning(): string | null {
    const balance = this.selectedBalance;
    if (!balance || this.estimatedDays === 0) return null;
    if (this.estimatedDays > balance.remainingDays) {
      return `This request needs ${this.estimatedDays} day(s), but only ${balance.remainingDays} remain for ${balance.leaveTypeName}.`;
    }
    return null;
  }

  onFieldChange(): void {
    this.saveDraft();
  }

  submit(): void {
    if (!this.leaveTypeId || !this.startDate || !this.endDate) {
      this.messageService.add({ severity: 'warn', summary: 'Missing fields', detail: 'Please fill in leave type and both dates.' });
      return;
    }

    this.submitting = true;
    this.leaveRequestService
      .create({
        employeeId: this.currentEmployee.employeeId(),
        leaveTypeId: this.leaveTypeId,
        startDate: toIsoDate(this.startDate),
        endDate: toIsoDate(this.endDate),
        reason: this.reason
      })
      .subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Submitted', detail: 'Leave request submitted successfully.' });
          this.clearForm();
        },
        error: (err) => {
          this.messageService.add({
            severity: 'error',
            summary: 'Could not submit',
            detail: err.error?.message ?? 'Something went wrong.'
          });
        },
        complete: () => (this.submitting = false)
      });
  }

  private clearForm(): void {
    this.leaveTypeId = null;
    this.startDate = null;
    this.endDate = null;
    this.reason = '';
    localStorage.removeItem(DRAFT_KEY);
  }

  private saveDraft(): void {
    const draft: Draft = {
      leaveTypeId: this.leaveTypeId,
      startDate: this.startDate ? toIsoDate(this.startDate) : null,
      endDate: this.endDate ? toIsoDate(this.endDate) : null,
      reason: this.reason
    };
    localStorage.setItem(DRAFT_KEY, JSON.stringify(draft));
  }

  private restoreDraft(): void {
    const stored = localStorage.getItem(DRAFT_KEY);
    if (!stored) return;

    const draft: Draft = JSON.parse(stored);
    this.leaveTypeId = draft.leaveTypeId;
    this.startDate = draft.startDate ? fromIsoDate(draft.startDate) : null;
    this.endDate = draft.endDate ? fromIsoDate(draft.endDate) : null;
    this.reason = draft.reason;
  }
}
