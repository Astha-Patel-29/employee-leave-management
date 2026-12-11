import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth';
import { AttendanceService } from '../../services/attendance';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard {

  userEmail = '';

  constructor(
    private router: Router,
    private authService: AuthService,
    private attendanceService: AttendanceService
  ) {}

  ngOnInit(): void {
    this.userEmail = this.authService.getUserEmail();
  }

  applyLeave(): void {
    this.router.navigate(['/apply-leave']);
  }

  // viewLeaves(): void {
  //   this.router.navigate(['/leaves']);
  // }

  // viewAttendance(): void {
  //   this.router.navigate(['/attendance']);
  // }

  markAttendance(): void {

    this.attendanceService.markPresent().subscribe({

      next: (response) => {

        console.log(
          'Attendance marked successfully:',
          response
        );

        alert('Attendance marked successfully!');

      },

      error: (error) => {

        console.error(
          'Error marking attendance:',
          error
        );

        alert(
          error.error?.message ||
          'Failed to mark attendance.'
        );

      }

    });
  }

  logout(): void {

    this.authService.logout();

    this.router.navigate(['/login']);
  }

  leaveHistory(): void {
    this.router.navigate(['/leave-history']);
  }

  goToAttendanceHistory(): void {
    this.router.navigate(['/attendance-history']);
  }
}