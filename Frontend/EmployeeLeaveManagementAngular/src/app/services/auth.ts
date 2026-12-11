import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'https://localhost:7060/api/Auth';

  constructor(private http: HttpClient) {}

  login(data: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      `${this.apiUrl}/login`,
      data
    );
  }

  saveToken(token: string): void {
    localStorage.setItem('token', token);
  }

  getEmployeeId(): number | null {

  const token = this.getToken();

  if (!token) {
    return null;
  }

  try {

    const payload = JSON.parse(
      atob(token.split('.')[1])
    );

    const employeeId =
      payload[
        'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'
      ] || payload.sub;

    return employeeId ? Number(employeeId) : null;

  } catch (error) {

    console.error('Invalid JWT token', error);

    return null;
  }
}

  getToken(): string | null {
    return localStorage.getItem('token');
  }

   // NEW: Get logged-in employee email
  getUserEmail(): string {

    const token = this.getToken();

    if (!token) {
      return '';
    }

    try {

      const payload = JSON.parse(
        atob(token.split('.')[1])
      );

      return (
        payload['email'] ||
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] ||
        ''
      );

    } catch (error) {

      console.error('Error reading email from token:', error);
      return '';

    }

  }

  // NEW: Logout
  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('employeeId');
  }

  isLoggedIn(): boolean {
    return this.getToken() !== null;
  }

  getRole(): string | null {

    const token = this.getToken();

    if (!token) {
      return null;
    }

    try {
      const payload = JSON.parse(
        atob(token.split('.')[1])
      );

      return payload[
        'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
      ] || payload.role || null;

    } catch (error) {
      console.error('Invalid JWT token', error);
      return null;
    }
  }
}