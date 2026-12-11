import { Component, OnInit, ChangeDetectorRef} from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

interface Employee {
  employeeId: number;
  firstName: string;
  lastName: string;
  email: string;
  department: string;
  designation: string;
  role: string;
}

@Component({
  selector: 'app-employee-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-management.html',
  styleUrl: './employee-management.css'
})
export class EmployeeManagement implements OnInit {

  employees: Employee[] = [];

  showForm = false;
  isEditMode = false;

  selectedEmployeeId: number | null = null;

  employee = {
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    department: '',
    designation: '',
    role: 'Employee'
  };

  private apiUrl = 'https://localhost:7060/api/Employee';

  constructor(private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadEmployees();
  }

  // Get all employees
  loadEmployees(): void {
  this.http.get<Employee[]>(this.apiUrl).subscribe({
    next: (data) => {
      this.employees = data;

      console.log('Employees loaded:', data);

      // Refresh the page view after API response
      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('Error loading employees:', error);
    }
  });
}

  // Open Add Employee form
  openAddForm(): void {
    this.isEditMode = false;
    this.selectedEmployeeId = null;

    this.employee = {
      firstName: '',
      lastName: '',
      email: '',
      password: '',
      department: '',
      designation: '',
      role: 'Employee'
    };

    this.showForm = true;
  }

  // Open Edit Employee form
  openEditForm(emp: Employee): void {
    this.isEditMode = true;
    this.selectedEmployeeId = emp.employeeId;

    this.employee = {
      firstName: emp.firstName,
      lastName: emp.lastName,
      email: emp.email,
      password: '',
      department: emp.department,
      designation: emp.designation,
      role: emp.role
    };

    this.showForm = true;
  }

  // Close form
  closeForm(): void {
    this.showForm = false;
  }

  // Add or Update employee
  saveEmployee(): void {

    if (
      !this.employee.firstName ||
      !this.employee.lastName ||
      !this.employee.email ||
      !this.employee.department ||
      !this.employee.designation ||
      !this.employee.role
    ) {
      alert('Please fill all required fields.');
      return;
    }

    // UPDATE
    if (this.isEditMode && this.selectedEmployeeId !== null) {

      const updateData = {
        firstName: this.employee.firstName,
        lastName: this.employee.lastName,
        email: this.employee.email,
        password: this.employee.password,
        department: this.employee.department,
        designation: this.employee.designation,
        role: this.employee.role
      };

      this.http.put(
        `${this.apiUrl}/${this.selectedEmployeeId}`,
        updateData
      ).subscribe({
        next: () => {
          alert('Employee updated successfully.');
          this.closeForm();
          this.loadEmployees();
        },
        error: (error) => {
          console.error('Error updating employee:', error);
          alert('Failed to update employee.');
        }
      });

    }

    // ADD
    else {

      if (!this.employee.password) {
        alert('Password is required for a new employee.');
        return;
      }

      this.http.post(this.apiUrl, this.employee).subscribe({
        next: () => {
          alert('Employee added successfully.');
          this.closeForm();
          this.loadEmployees();
        },
        error: (error) => {
          console.error('Error adding employee:', error);
          alert('Failed to add employee.');
        }
      });
    }
  }

  // Delete employee
  deleteEmployee(id: number): void {

    const confirmDelete = confirm(
      'Are you sure you want to delete this employee?'
    );

    if (!confirmDelete) {
      return;
    }

    this.http.delete(`${this.apiUrl}/${id}`).subscribe({
      next: () => {
        alert('Employee deleted successfully.');
        this.loadEmployees();
      },
      error: (error) => {
        console.error('Error deleting employee:', error);
        alert('Failed to delete employee.');
      }
    });
  }
}