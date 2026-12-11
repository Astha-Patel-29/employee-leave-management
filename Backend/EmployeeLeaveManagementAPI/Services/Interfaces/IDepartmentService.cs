using EmployeeLeaveManagementAPI.DTOs.Department;

namespace EmployeeLeaveManagementAPI.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentDto>> GetAllDepartmentsAsync();

        Task<DepartmentDto?> GetDepartmentByIdAsync(int id);

        Task<DepartmentDto> AddDepartmentAsync(
            AddDepartmentDto dto);

        Task<bool> UpdateDepartmentAsync(
            int id,
            UpdateDepartmentDto dto);

        Task<bool> DeleteDepartmentAsync(int id);
    }
}