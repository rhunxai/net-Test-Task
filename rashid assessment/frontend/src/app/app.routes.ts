import { Routes } from '@angular/router';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { ApplyLeaveComponent } from './pages/apply-leave/apply-leave.component';
import { ApprovalsComponent } from './pages/approvals/approvals.component';
import { LeaveTypesComponent } from './pages/leave-types/leave-types.component';

export const routes: Routes = [
  { path: '', component: DashboardComponent },
  { path: 'apply-leave', component: ApplyLeaveComponent },
  { path: 'approvals', component: ApprovalsComponent },
  { path: 'leave-types', component: LeaveTypesComponent },
  { path: '**', redirectTo: '' }
];
