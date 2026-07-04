import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ToastModule } from 'primeng/toast';
import { SelectModule } from 'primeng/select';
import { FormsModule } from '@angular/forms';
import { MessageService } from 'primeng/api';

import { Employee } from './models';
import { EmployeeService } from './services/employee.service';
import { CurrentEmployeeService } from './services/current-employee.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, ToastModule, SelectModule, FormsModule],
  providers: [MessageService],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  employees: Employee[] = [];

  constructor(
    private employeeService: EmployeeService,
    public currentEmployee: CurrentEmployeeService
  ) {}

  ngOnInit(): void {
    this.employeeService.getAll().subscribe((employees) => (this.employees = employees));
  }

  onEmployeeChange(id: number): void {
    this.currentEmployee.setEmployeeId(id);
  }
}
