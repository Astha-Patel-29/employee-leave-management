using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Repositories.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<Attendance> AddAttendanceAsync(Attendance attendance);

        Task<List<Attendance>> GetAttendanceByEmployeeIdAsync(
            int employeeId);

        Task<Attendance?> GetAttendanceByEmployeeAndDateAsync(
            int employeeId,
            DateTime date);
    }
}