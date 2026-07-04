import { Injectable, signal } from '@angular/core';

const STORAGE_KEY = 'hr-leaves.current-employee-id';

// there's no login in this app (single-user assumption per the brief), so we
// just let the nav bar switch between employees and remember the choice
@Injectable({ providedIn: 'root' })
export class CurrentEmployeeService {
  readonly employeeId = signal<number>(this.readStored());

  setEmployeeId(id: number): void {
    this.employeeId.set(id);
    localStorage.setItem(STORAGE_KEY, String(id));
  }

  private readStored(): number {
    const stored = localStorage.getItem(STORAGE_KEY);
    return stored ? Number(stored) : 1;
  }
}
