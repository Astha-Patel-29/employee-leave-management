using EmployeeLeaveManagementAPI.DTOs.Department;
using EmployeeLeaveManagementAPI.Models;
using EmployeeLeaveManagementAPI.Repositories.Interfaces;
using EmployeeLeaveManagementAPI.Services.Interfaces;

namespace EmployeeLeaveManagementAPI.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentService(
            IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DepartmentDto>>
            GetAllDepartmentsAsync()
        {
            var departments = await _repository.GetAllAsync();

            var result = new List<DepartmentDto>();

            foreach (var department in departments)
            {
                var employeeCount =
                    await _repository.GetEmployeeCountAsync(
                        department.DepartmentName);

                result.Add(new DepartmentDto
                {
                    DepartmentId = department.DepartmentId,
                    DepartmentName = department.DepartmentName,
                    EmployeeCount = employeeCount
                });
            }

            return result;
        }

        public async Task<DepartmentDto?>
            GetDepartmentByIdAsync(int id)
        {
            var department =
                await _repository.GetByIdAsync(id);

            if (department == null)
            {
                return null;
            }

            var employeeCount =
                await _repository.GetEmployeeCountAsync(
                    department.DepartmentName);

            return new DepartmentDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                EmployeeCount = employeeCount
            };
        }

        public async Task<DepartmentDto>
            AddDepartmentAsync(AddDepartmentDto dto)
        {
            var existing =
                await _repository.GetByNameAsync(
                    dto.DepartmentName.Trim());

            if (existing != null)
            {
                throw new ArgumentException(
                    "Department already exists.");
            }

            var department = new Department
            {
                DepartmentName = dto.DepartmentName.Trim()
            };

            await _repository.AddAsync(department);

            return new DepartmentDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                EmployeeCount = 0
            };
        }

        public async Task<bool>
            UpdateDepartmentAsync(
                int id,
                UpdateDepartmentDto dto)
        {
            var department =
                await _repository.GetByIdAsync(id);

            if (department == null)
            {
                return false;
            }

            var existing =
                await _repository.GetByNameAsync(
                    dto.DepartmentName.Trim());

            if (existing != null &&
                existing.DepartmentId != id)
            {
                throw new ArgumentException(
                    "Department already exists.");
            }

            department.DepartmentName =
                dto.DepartmentName.Trim();

            await _repository.UpdateAsync(department);

            return true;
        }

        public async Task<bool>
            DeleteDepartmentAsync(int id)
        {
            var department =
                await _repository.GetByIdAsync(id);

            if (department == null)
            {
                return false;
            }

            var employeeCount =
                await _repository.GetEmployeeCountAsync(
                    department.DepartmentName);

            if (employeeCount > 0)
            {
                throw new ArgumentException(
                    "Department cannot be deleted because employees are assigned to it.");
            }

            await _repository.DeleteAsync(department);

            return true;
        }
    }
}