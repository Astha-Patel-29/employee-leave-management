import { Component, OnInit, ChangeDetectorRef} from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

interface Department {
  departmentId: number;
  departmentName: string;
  employeeCount: number;
}

@Component({
  selector: 'app-department-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './department-management.html',
  styleUrl: './department-management.css'
})
export class DepartmentManagement implements OnInit {

  departments: Department[] = [];

  departmentName = '';

  showForm = false;

  isEditMode = false;

  editingDepartmentId: number | null = null;

  message = '';

  errorMessage = '';

  private apiUrl =
    'https://localhost:7060/api/Department';

  constructor(private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadDepartments();
  }

  // Get all departments
  loadDepartments(): void {

  this.http.get<Department[]>(this.apiUrl).subscribe({

    next: (data) => {

      console.log('Departments loaded:', data);

      this.departments = [...data];

      console.log(
        'Department count:',
        this.departments.length
      );

      this.cdr.detectChanges();
    },

    error: (error) => {

      console.error(
        'Error loading departments:',
        error
      );

      this.errorMessage =
        'Unable to load departments.';

      this.cdr.detectChanges();
    }

  });
}

  // Open Add Department form
  openAddForm(): void {

    this.showForm = true;

    this.isEditMode = false;

    this.editingDepartmentId = null;

    this.departmentName = '';

    this.message = '';

    this.errorMessage = '';
  }

  // Open Edit Department form
  openEditForm(department: Department): void {

    this.showForm = true;

    this.isEditMode = true;

    this.editingDepartmentId =
      department.departmentId;

    this.departmentName =
      department.departmentName;

    this.message = '';

    this.errorMessage = '';
  }

  // Close form
  closeForm(): void {

    this.showForm = false;

    this.departmentName = '';

    this.isEditMode = false;

    this.editingDepartmentId = null;

    this.message = '';

    this.errorMessage = '';
  }

  // Add or Update department
  saveDepartment(): void {

    this.message = '';

    this.errorMessage = '';

    const name =
      this.departmentName.trim();

    if (!name) {

      this.errorMessage =
        'Please enter department name.';

      return;
    }

    // EDIT
    if (
      this.isEditMode &&
      this.editingDepartmentId !== null
    ) {

      const data = {
        departmentName: name
      };

      this.http.put(
        `${this.apiUrl}/${this.editingDepartmentId}`,
        data
      ).subscribe({

        next: () => {

          this.message =
            'Department updated successfully.';

          this.loadDepartments();

          setTimeout(() => {
            this.closeForm();
          }, 700);
        },

        error: (error) => {

          console.error(
            'Error updating department:',
            error
          );

          this.errorMessage =
            error.error?.message ||
            'Unable to update department.';
        }

      });

      return;
    }

    // ADD
    const data = {
      departmentName: name
    };

    this.http.post<Department>(
      this.apiUrl,
      data
    ).subscribe({

      next: (department) => {

        this.message =
          'Department added successfully.';

        this.departments.push(department);

        setTimeout(() => {
          this.closeForm();
        }, 700);
      },

      error: (error) => {

        console.error(
          'Error adding department:',
          error
        );

        this.errorMessage =
          error.error?.message ||
          'Unable to add department.';
      }

    });
  }

  // Delete department
  deleteDepartment(department: Department): void {

    const confirmed =
      confirm(
        `Are you sure you want to delete ${department.departmentName}?`
      );

    if (!confirmed) {
      return;
    }

    this.http.delete(
      `${this.apiUrl}/${department.departmentId}`
    ).subscribe({

      next: () => {

        this.departments =
          this.departments.filter(
            d =>
              d.departmentId !==
              department.departmentId
          );

        this.message =
          'Department deleted successfully.';
      },

      error: (error) => {

        console.error(
          'Error deleting department:',
          error
        );

        this.errorMessage =
          error.error?.message ||
          'Unable to delete department.';
      }

    });
  }
}