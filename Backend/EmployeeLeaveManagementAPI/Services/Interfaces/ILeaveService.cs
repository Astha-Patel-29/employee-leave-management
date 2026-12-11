using EmployeeLeaveManagementAPI.DTOs.Leave;

namespace EmployeeLeaveManagementAPI.Services.Interfaces
{
    public interface ILeaveService
    {
        Task<LeaveDto> ApplyLeaveAsync(AddLeaveDto addLeaveDto);

        Task<List<LeaveDto>> GetAllLeavesAsync();

        Task<LeaveDto?> GetLeaveByIdAsync(int id);

        Task<List<LeaveDto>> GetEmployeeLeavesAsync(int employeeId);

        Task<bool> UpdateLeaveStatusAsync(
            int id,
            UpdateLeaveStatusDto updateLeaveStatusDto);

        Task<bool> DeleteLeaveAsync(int id);

        Task<bool> CancelLeaveAsync(int leaveId, int employeeId);
    }
}