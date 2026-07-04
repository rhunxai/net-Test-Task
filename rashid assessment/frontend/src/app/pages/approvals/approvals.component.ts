import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { MessageService } from 'primeng/api';

import { LeaveRequest } from '../../models';
import { LeaveRequestService } from '../../services/leave-request.service';

@Component({
  selector: 'app-approvals',
  standalone: true,
  imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule],
  templateUrl: './approvals.component.html',
  styleUrl: './approvals.component.scss'
})
export class ApprovalsComponent implements OnInit {
  requests: LeaveRequest[] = [];
  selected: LeaveRequest[] = [];
  rejectionComments: Record<number, string> = {};

  constructor(private leaveRequestService: LeaveRequestService, private messageService: MessageService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.leaveRequestService.getAll({ status: 'Pending' }).subscribe((requests) => {
      this.requests = requests;
      this.selected = [];
    });
  }

  approve(request: LeaveRequest): void {
    this.leaveRequestService.review(request.id, true).subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: 'Approved', detail: `Approved ${request.employeeName}'s request.` });
        this.load();
      },
      error: (err) => this.showError(err)
    });
  }

  reject(request: LeaveRequest): void {
    const comment = this.rejectionComments[request.id];
    this.leaveRequestService.review(request.id, false, comment).subscribe({
      next: () => {
        this.messageService.add({ severity: 'info', summary: 'Rejected', detail: `Rejected ${request.employeeName}'s request.` });
        this.load();
      },
      error: (err) => this.showError(err)
    });
  }

  bulkApprove(): void {
    this.bulkReview(true);
  }

  bulkReject(): void {
    this.bulkReview(false);
  }

  private bulkReview(approve: boolean): void {
    if (!this.selected.length) return;

    const ids = this.selected.map((r) => r.id);
    this.leaveRequestService.bulkReview(ids, approve).subscribe({
      next: (updated) => {
        this.messageService.add({
          severity: 'success',
          summary: approve ? 'Bulk approved' : 'Bulk rejected',
          detail: `${updated.length} request(s) updated.`
        });
        this.load();
      },
      error: (err) => this.showError(err)
    });
  }

  private showError(err: any): void {
    this.messageService.add({ severity: 'error', summary: 'Action failed', detail: err.error?.message ?? 'Something went wrong.' });
  }
}
