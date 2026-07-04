import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { ToggleSwitchModule } from 'primeng/toggleswitch';
import { MessageService } from 'primeng/api';

import { LeaveType } from '../../models';
import { LeaveTypeService } from '../../services/leave-type.service';

@Component({
  selector: 'app-leave-types',
  standalone: true,
  imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, InputNumberModule, ToggleSwitchModule],
  templateUrl: './leave-types.component.html',
  styleUrl: './leave-types.component.scss'
})
export class LeaveTypesComponent implements OnInit {
  leaveTypes: LeaveType[] = [];

  editingId: number | null = null;
  name = '';
  defaultDaysPerYear = 0;
  isAccrued = false;
  accrualRatePerMonth = 0;

  constructor(private leaveTypeService: LeaveTypeService, private messageService: MessageService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.leaveTypeService.getAll().subscribe((types) => (this.leaveTypes = types));
  }

  edit(leaveType: LeaveType): void {
    this.editingId = leaveType.id;
    this.name = leaveType.name;
    this.defaultDaysPerYear = leaveType.defaultDaysPerYear;
    this.isAccrued = leaveType.isAccrued;
    this.accrualRatePerMonth = leaveType.accrualRatePerMonth;
  }

  resetForm(): void {
    this.editingId = null;
    this.name = '';
    this.defaultDaysPerYear = 0;
    this.isAccrued = false;
    this.accrualRatePerMonth = 0;
  }

  save(): void {
    if (!this.name.trim()) {
      this.messageService.add({ severity: 'warn', summary: 'Missing name', detail: 'Please enter a leave type name.' });
      return;
    }

    const payload = {
      name: this.name,
      defaultDaysPerYear: this.defaultDaysPerYear,
      isAccrued: this.isAccrued,
      accrualRatePerMonth: this.isAccrued ? this.accrualRatePerMonth : 0
    };

    const request = this.editingId
      ? this.leaveTypeService.update(this.editingId, payload)
      : this.leaveTypeService.create(payload);

    request.subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: this.editingId ? 'Updated' : 'Created',
          detail: `Leave type saved.`
        });
        this.resetForm();
        this.load();
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'Save failed', detail: err.error?.message ?? 'Something went wrong.' });
      }
    });
  }
}
