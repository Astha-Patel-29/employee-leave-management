import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

interface Leave {
  leaveId: number;
  employeeId: number;
  leaveType: string;
  startDate: string;
  endDate: string;
  reason: string;
  status: string;
}

@Component({
  selector: 'app-leave-management',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './leave-management.html',
  styleUrl: './leave-management.css'
})
export class LeaveManagement implements OnInit {

  leaves: Leave[] = [];

  private apiUrl = 'https://localhost:7060/api/Leave';

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadLeaves();
  }

  // Load all leave requests
  loadLeaves(): void {

    this.http.get<Leave[]>(this.apiUrl).subscribe({

      next: (data) => {

        console.log('Leaves loaded:', data);

        this.leaves = data;

        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error('Error loading leaves:', error);
        console.error('Status:', error.status);
        console.error('Error body:', error.error);

      }

    });
  }


  // Approve leave
  approveLeave(leaveId: number): void {

    const confirmApprove = confirm(
      'Are you sure you want to approve this leave?'
    );

    if (!confirmApprove) {
      return;
    }

    const data = {
      status: 'Approved'
    };

    this.http.put(
      `${this.apiUrl}/${leaveId}/status`,
      data
    ).subscribe({

      next: () => {

        alert('Leave approved successfully.');

        this.loadLeaves();
      },

      error: (error) => {

        console.error('Error approving leave:', error);

        alert('Failed to approve leave.');
      }

    });
  }


  // Reject leave
  rejectLeave(leaveId: number): void {

    const confirmReject = confirm(
      'Are you sure you want to reject this leave?'
    );

    if (!confirmReject) {
      return;
    }

    const data = {
      status: 'Rejected'
    };

    this.http.put(
      `${this.apiUrl}/${leaveId}/status`,
      data
    ).subscribe({

      next: () => {

        alert('Leave rejected successfully.');

        this.loadLeaves();
      },

      error: (error) => {

        console.error('Error rejecting leave:', error);

        alert('Failed to reject leave.');
      }

    });
  }


  // Delete leave
  deleteLeave(leaveId: number): void {

    const confirmDelete = confirm(
      'Are you sure you want to delete this leave request?'
    );

    if (!confirmDelete) {
      return;
    }

    this.http.delete(
      `${this.apiUrl}/${leaveId}`
    ).subscribe({

      next: () => {

        alert('Leave deleted successfully.');

        this.loadLeaves();
      },

      error: (error) => {

        console.error('Error deleting leave:', error);

        alert('Failed to delete leave.');
      }

    });
  }


  // Pending count
  getPendingCount(): number {

    return this.leaves.filter(
      leave => leave.status === 'Pending'
    ).length;
  }


  // Approved count
  getApprovedCount(): number {

    return this.leaves.filter(
      leave => leave.status === 'Approved'
    ).length;
  }


  // Rejected count
  getRejectedCount(): number {

    return this.leaves.filter(
      leave => leave.status === 'Rejected'
    ).length;
  }

}