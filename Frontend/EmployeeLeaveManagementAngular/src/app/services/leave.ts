import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AddLeave {
  employeeId: number;
  leaveType: string;
  startDate: string;
  endDate: string;
  reason: string;
}

export interface Leave {
  leaveId: number;
  employeeId: number;
  leaveType: string;
  startDate: string;
  endDate: string;
  reason: string;
  status: string;
  appliedDate: string;
}

@Injectable({
  providedIn: 'root'
})
export class LeaveService {

  private apiUrl = 'https://localhost:7060/api/Leave';

  constructor(private http: HttpClient) {}

  applyLeave(leave: AddLeave): Observable<Leave> {
    return this.http.post<Leave>(this.apiUrl, leave);
  }

  getMyLeaves(): Observable<Leave[]> {
  return this.http.get<Leave[]>(
    `${this.apiUrl}/my-leaves`
  );
}

  /* getEmployeeLeaves(employeeId: number): Observable<Leave[]> {
    return this.http.get<Leave[]>(
      `${this.apiUrl}/employee/${employeeId}`
    );
  } */

  getLeaveById(id: number): Observable<Leave> {
    return this.http.get<Leave>(
      `${this.apiUrl}/${id}`
    );
  }

  cancelLeave(leaveId: number) {
  return this.http.delete(
    `${this.apiUrl}/${leaveId}/cancel`
  );
}
}