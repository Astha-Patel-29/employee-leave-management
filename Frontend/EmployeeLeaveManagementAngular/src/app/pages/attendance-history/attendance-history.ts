import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AttendanceService, Attendance } from '../../services/attendance';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-attendance-history',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './attendance-history.html',
  styleUrl: './attendance-history.css'
})
export class AttendanceHistory implements OnInit {

  attendances: Attendance[] = [];
  errorMessage = '';
  userEmail = '';

  constructor(
    private attendanceService: AttendanceService,
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    // Get logged-in employee email
    this.userEmail = this.authService.getUserEmail();

    // Load attendance history
    this.loadAttendanceHistory();
  }

  loadAttendanceHistory(): void {

    this.attendanceService.getMyAttendance().subscribe({

      next: (data) => {

        console.log('My attendance:', data);

        // Store attendance data
        this.attendances = [...data];

        console.log(
          'Number of attendance records:',
          this.attendances.length
        );

        // Update UI
        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error(
          'Error loading attendance history:',
          error
        );

        this.errorMessage =
          'Failed to load attendance history.';

        this.cdr.detectChanges();
      }

    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}