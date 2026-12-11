using EmployeeLeaveManagementAPI.DTOs.Attendance;

namespace EmployeeLeaveManagementAPI.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<AttendanceDto> MarkPresentAsync(int employeeId);

        Task<List<AttendanceDto>> GetMyAttendanceAsync(
            int employeeId);
    }
}