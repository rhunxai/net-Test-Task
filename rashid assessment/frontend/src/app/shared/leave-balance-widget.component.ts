import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProgressBarModule } from 'primeng/progressbar';
import { LeaveBalance } from '../models';

@Component({
  selector: 'app-leave-balance-widget',
  standalone: true,
  imports: [CommonModule, ProgressBarModule],
  template: `
    <div class="card">
      <h3>Leave Balance</h3>
      <div class="balance-row" *ngFor="let b of balances">
        <div class="balance-label">
          <span>{{ b.leaveTypeName }}</span>
          <span>{{ b.remainingDays }} / {{ b.allocatedDays }} days left</span>
        </div>
        <p-progressBar [value]="usedPercent(b)" [showValue]="false"></p-progressBar>
      </div>
      <p *ngIf="!balances.length" class="empty">No balances found.</p>
    </div>
  `,
  styles: [
    `
      .balance-row {
        margin-bottom: 0.9rem;
      }
      .balance-label {
        display: flex;
        justify-content: space-between;
        font-size: 0.9rem;
        margin-bottom: 0.25rem;
        color: #334155;
      }
      .empty {
        color: #94a3b8;
      }
    `
  ]
})
export class LeaveBalanceWidgetComponent {
  @Input() balances: LeaveBalance[] = [];

  usedPercent(b: LeaveBalance): number {
    if (b.allocatedDays === 0) return 0;
    return Math.round((b.usedDays / b.allocatedDays) * 100);
  }
}
