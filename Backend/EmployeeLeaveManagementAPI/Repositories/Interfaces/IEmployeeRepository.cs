using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task<Employee?> GetEmployeeByEmailAsync(string email);

        Task<Employee> AddEmployeeAsync(Employee employee);

        Task UpdateEmployeeAsync(Employee employee);

        Task DeleteEmployeeAsync(Employee employee);
    }
}