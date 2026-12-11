using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Repositories.Interfaces
{
    public interface ILeaveRepository
    {
        Task<Leave> AddLeaveAsync(Leave leave);

        Task<List<Leave>> GetAllLeavesAsync();

        Task<Leave?> GetLeaveByIdAsync(int id);

        Task<List<Leave>> GetLeavesByEmployeeIdAsync(int employeeId);

        Task UpdateLeaveAsync(Leave leave);

        Task DeleteLeaveAsync(Leave leave);
    }
}