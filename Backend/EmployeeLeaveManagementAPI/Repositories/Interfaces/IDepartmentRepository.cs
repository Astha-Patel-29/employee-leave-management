using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAllAsync();

        Task<Department?> GetByIdAsync(int id);

        Task<Department?> GetByNameAsync(string name);

        Task AddAsync(Department department);

        Task UpdateAsync(Department department);

        Task DeleteAsync(Department department);

        Task<int> GetEmployeeCountAsync(string departmentName);
    }
}