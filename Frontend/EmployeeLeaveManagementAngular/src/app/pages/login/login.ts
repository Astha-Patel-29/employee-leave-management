import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    FormsModule,
    CommonModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  email = '';
  password = '';
  errorMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login(): void {

    this.errorMessage = '';

    const loginData = {
      email: this.email,
      password: this.password
    };

    this.authService.login(loginData).subscribe({
      next: (response) => {

  console.log('Login successful');

  // Save JWT token
  this.authService.saveToken(response.token);

  // Get employee ID from JWT
  const employeeId = this.authService.getEmployeeId();

        if (employeeId) {
          localStorage.setItem('employeeId', employeeId.toString());
        }

        const role = this.authService.getRole();

        if (role === 'Admin') {
          this.router.navigate(['/admin/dashboard']);
        } else {
          this.router.navigate(['/dashboard']);
        }
},

      error: (error) => {

        console.error(error);

        this.errorMessage = 'Invalid email or password.';
      }
    });
  }
}