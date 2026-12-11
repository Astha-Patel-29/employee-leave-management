using EmployeeLeaveManagementAPI.DTOs.Employee;
using EmployeeLeaveManagementAPI.Models;
using EmployeeLeaveManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

            var employeeDtos = employees.Select(employee => new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Department = employee.Department,
                Designation = employee.Designation,
                Role = employee.Role
            }).ToList();

            return Ok(employeeDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployeeById(int id)
        {
            // Find employee by ID from database
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            // Check if employee exists
            if (employee == null)
            {
                return NotFound();
            }

            // Convert Employee to EmployeeDto
            var employeeDto = new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Department = employee.Department,
                Designation = employee.Designation,
                Role = employee.Role
            };

            return Ok(employeeDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            employee.FirstName = updateEmployeeDto.FirstName;
            employee.LastName = updateEmployeeDto.LastName;
            employee.Email = updateEmployeeDto.Email;
            employee.Password = updateEmployeeDto.Password;
            employee.Department = updateEmployeeDto.Department;
            employee.Designation = updateEmployeeDto.Designation;
            employee.Role = updateEmployeeDto.Role;

            await _employeeService.UpdateEmployeeAsync(employee);

            return NoContent();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EmployeeDto>> AddEmployee(AddEmployeeDto addEmployeeDto)
        {
            var employee = new Employee
            {
                FirstName = addEmployeeDto.FirstName,
                LastName = addEmployeeDto.LastName,
                Email = addEmployeeDto.Email,
                Password = addEmployeeDto.Password,
                Department = addEmployeeDto.Department,
                Designation = addEmployeeDto.Designation,
                Role = addEmployeeDto.Role,
                CreatedDate = DateTime.UtcNow
            };


            await _employeeService.AddEmployeeAsync(employee);

            var employeeDto = new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Department = employee.Department,
                Designation = employee.Designation,
                Role = employee.Role
            };

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.EmployeeId },
                employeeDto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            await _employeeService.DeleteEmployeeAsync(employee);

            return NoContent();
        }
    }
}