import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { LeaveService, AddLeave } from '../../services/leave';

@Component({
  selector: 'app-apply-leave',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './apply-leave.html',
  styleUrl: './apply-leave.css'
})
export class ApplyLeave {

  leaveType = '';
  startDate = '';
  endDate = '';
  reason = '';

  successMessage = '';
  errorMessage = '';

  constructor(
    private leaveService: LeaveService,
    private router: Router
  ) {}

  applyLeave(): void {

    this.successMessage = '';
    this.errorMessage = '';

    const employeeId = Number(localStorage.getItem('employeeId'));

    if (!employeeId) {
      this.errorMessage = 'Employee information not found. Please login again.';
      return;
    }

    const leave: AddLeave = {
      employeeId: employeeId,
      leaveType: this.leaveType,
      startDate: this.startDate,
      endDate: this.endDate,
      reason: this.reason
    };

    this.leaveService.applyLeave(leave).subscribe({
      next: (response) => {
        console.log('Leave applied successfully', response);

        this.successMessage = 'Leave applied successfully.';
        this.errorMessage = '';

        this.leaveType = '';
        this.startDate = '';
        this.endDate = '';
        this.reason = '';
      },

      error: (error) => {
        console.error(error);

        if (error.status === 401) {
          this.errorMessage = 'Session expired. Please login again.';
        } else if (error.status === 400) {
          this.errorMessage =
            error.error?.message || 'Invalid leave details.';
        } else {
          this.errorMessage = 'Failed to apply leave.';
        }
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }
}