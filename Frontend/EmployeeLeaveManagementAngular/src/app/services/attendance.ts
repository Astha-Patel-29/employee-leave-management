import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Attendance {
  attendanceId: number;
  employeeId: number;
  date: string;
  type: string;
}

@Injectable({
  providedIn: 'root'
})
export class AttendanceService {

  private apiUrl = 'https://localhost:7060/api/Attendance';

  constructor(private http: HttpClient) {}

  markPresent(): Observable<Attendance> {
    return this.http.post<Attendance>(
      `${this.apiUrl}/mark-present`,
      {}
    );
  }

  getMyAttendance(): Observable<Attendance[]> {
    return this.http.get<Attendance[]>(
      `${this.apiUrl}/my-attendance`
    );
  }
}