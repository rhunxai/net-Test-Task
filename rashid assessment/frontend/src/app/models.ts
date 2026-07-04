export interface Employee {
  id: number;
  fullName: string;
  email: string;
  hireDate: string;
}

export interface LeaveType {
  id: number;
  name: string;
  defaultDaysPerYear: number;
  isAccrued: boolean;
  accrualRatePerMonth: number;
}

export type LeaveStatus = 'Pending' | 'Approved' | 'Rejected' | 'Cancelled';

export interface LeaveRequest {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  startDate: string;
  endDate: string;
  daysRequested: number;
  reason: string;
  status: LeaveStatus;
  rejectionComment: string | null;
  createdAt: string;
}

export interface CreateLeaveRequest {
  employeeId: number;
  leaveTypeId: number;
  startDate: string;
  endDate: string;
  reason: string;
}

export interface LeaveBalance {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  year: number;
  allocatedDays: number;
  usedDays: number;
  remainingDays: number;
  accruedToDate: number | null;
}

export interface Settlement {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  adjustmentDays: number;
  reason: string;
  createdAt: string;
}
