using EmployeeLeaveManagementAPI.Models;
using EmployeeLeaveManagementAPI.Repositories.Interfaces;
using EmployeeLeaveManagementAPI.Services.Interfaces;
using EmployeeLeaveManagementAPI.Services.Security;

namespace EmployeeLeaveManagementAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IPasswordService _passwordService;

        public EmployeeService(
    IEmployeeRepository employeeRepository,
    IPasswordService passwordService)
        {
            _employeeRepository = employeeRepository;
            _passwordService = passwordService;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _employeeRepository.GetAllEmployeesAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeRepository.GetEmployeeByIdAsync(id);
        }

        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            employee.Password = _passwordService.HashPassword(employee.Password);

            return await _employeeRepository.AddEmployeeAsync(employee);
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _employeeRepository.UpdateEmployeeAsync(employee);
        }

        public async Task DeleteEmployeeAsync(Employee employee)
        {
            await _employeeRepository.DeleteEmployeeAsync(employee);
        }
    }
}