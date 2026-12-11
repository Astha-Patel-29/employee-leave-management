import { Component, OnInit, ChangeDetectorRef} from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, RouterLink],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard implements OnInit {

  totalEmployees = 0;
  totalDepartments = 0;
  employeesOnLeaveToday: any[] = [];

  private employeeApiUrl = 'https://localhost:7060/api/Employee';
  private leaveApiUrl = 'https://localhost:7060/api/Leave';

  constructor(private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadTotalEmployees();
    this.loadTotalDepartments();
    this.loadEmployeesOnLeaveToday();
  }

  // Total Employees
  loadTotalEmployees(): void {
  this.http.get<any[]>(this.employeeApiUrl).subscribe({
    next: (employees) => {
      console.log('EMPLOYEE API SUCCESS:', employees);

      this.totalEmployees = employees.length;

      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('EMPLOYEE API ERROR:', error);
      console.error('Status:', error.status);
      console.error('Message:', error.message);
      console.error('Error body:', error.error);
    }
  });
}

  loadTotalDepartments(): void {

    this.http.get<any[]>(this.employeeApiUrl).subscribe({

      next: (employees) => {

        const departments = employees
          .map(employee => employee.department)
          .filter(department => department);

        const uniqueDepartments = new Set(departments);

        this.totalDepartments = uniqueDepartments.size;

        console.log(
          'Total Departments:',
          this.totalDepartments
        );

        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error(
          'Error loading departments:',
          error
        );

      }

    });

  }

  // Employees who are on approved leave today
  loadEmployeesOnLeaveToday(): void {

    this.http.get<any[]>(this.leaveApiUrl).subscribe({
      next: (leaves) => {

        const today = new Date().toISOString().split('T')[0];

        this.employeesOnLeaveToday = leaves.filter((leave) => {

          if (leave.status !== 'Approved') {
            return false;
          }

          const startDate = new Date(leave.startDate)
            .toISOString()
            .split('T')[0];

          const endDate = new Date(leave.endDate)
            .toISOString()
            .split('T')[0];

          return today >= startDate && today <= endDate;
        });

        console.log(
        'EMPLOYEES ON LEAVE TODAY:',
        this.employeesOnLeaveToday
      );

      this.cdr.detectChanges();
      },

      error: (error) => {
      console.error('LEAVE API ERROR:', error);
      console.error('Status:', error.status);
      console.error('Message:', error.message);
      console.error('Error body:', error.error);
    }
    });
  }

}