using EmployeeLeaveManagementAPI.DTOs.Attendance;
using EmployeeLeaveManagementAPI.Models;
using EmployeeLeaveManagementAPI.Repositories.Interfaces;
using EmployeeLeaveManagementAPI.Services.Interfaces;

namespace EmployeeLeaveManagementAPI.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;

        public AttendanceService(
            IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task<AttendanceDto> MarkPresentAsync(
            int employeeId)
        {
            var today = DateTime.UtcNow.Date;

            // Check if employee already marked attendance today
            var existingAttendance =
                await _attendanceRepository
                    .GetAttendanceByEmployeeAndDateAsync(
                        employeeId,
                        today);

            if (existingAttendance != null)
            {
                throw new ArgumentException(
                    "Attendance already marked for today.");
            }

            var attendance = new Attendance
            {
                EmployeeId = employeeId,
                Date = today,
                Type = "Present"
            };

            var createdAttendance =
                await _attendanceRepository
                    .AddAttendanceAsync(attendance);

            return MapToDto(createdAttendance);
        }

        public async Task<List<AttendanceDto>>
            GetMyAttendanceAsync(int employeeId)
        {
            var attendance =
                await _attendanceRepository
                    .GetAttendanceByEmployeeIdAsync(employeeId);

            return attendance
                .Select(MapToDto)
                .ToList();
        }

        private static AttendanceDto MapToDto(
            Attendance attendance)
        {
            return new AttendanceDto
            {
                AttendanceId = attendance.AttendanceId,
                EmployeeId = attendance.EmployeeId,
                Date = attendance.Date,
                Type = attendance.Type
            };
        }
    }
}