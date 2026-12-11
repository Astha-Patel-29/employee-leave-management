import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { LeaveService, Leave } from '../../services/leave';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-leave-history',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './leave-history.html',
  styleUrl: './leave-history.css'
})
export class LeaveHistory implements OnInit {

  leaves: Leave[] = [];
  errorMessage = '';
  successMessage = '';
  userEmail = '';  

  constructor(
    private leaveService: LeaveService,
    private router: Router,
    private cdr: ChangeDetectorRef,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
  this.userEmail = this.authService.getUserEmail();
  this.loadLeaveHistory();
}

  loadLeaveHistory(): void {

    this.leaveService.getMyLeaves().subscribe({

      next: (data) => {

        console.log('My leave history:', data);

        // Create a new array
        this.leaves = [...data];

        // Force Angular to update the HTML
        this.cdr.detectChanges();

        console.log('Number of leaves:', this.leaves.length);
      },

      error: (error) => {

        console.error('Error loading leave history:', error);

        this.errorMessage = 'Failed to load leave history.';

        this.cdr.detectChanges();
      }

    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }

  viewLeave(leave: Leave): void {
    console.log('Selected leave:', leave);
  }

  cancelLeave(leave: Leave): void {

  const confirmCancel = confirm(
    'Are you sure you want to cancel this leave?'
  );

  if (!confirmCancel) {
    return;
  }

  // Clear old messages
  this.successMessage = '';
  this.errorMessage = '';

  this.leaveService.cancelLeave(leave.leaveId).subscribe({

    next: () => {

      console.log('Leave cancelled successfully');

      // Show success message
      this.successMessage = 'Leave cancelled successfully.';

      // Immediately remove cancelled leave from table
      this.leaves = this.leaves.filter(
        l => l.leaveId !== leave.leaveId
      );

      // Force UI update
      this.cdr.detectChanges();

    },

    error: (error) => {

      console.error('Error cancelling leave:', error);

      this.errorMessage =
        error.error?.message ||
        'Failed to cancel leave.';

      this.successMessage = '';

      this.cdr.detectChanges();
    }

  });
}

 logout(): void {
  this.authService.logout();
  this.router.navigate(['/login']);
 }

 goToAttendanceHistory(): void {
  this.router.navigate(['/attendance-history']);
}
}