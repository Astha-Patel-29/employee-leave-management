using EmployeeLeaveManagementAPI.DTOs.Department;
using EmployeeLeaveManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(
            IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<DepartmentDto>>>
            GetDepartments()
        {
            var departments =
                await _departmentService.GetAllDepartmentsAsync();

            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentDto>>
            GetDepartment(int id)
        {
            var department =
                await _departmentService.GetDepartmentByIdAsync(id);

            if (department == null)
            {
                return NotFound();
            }

            return Ok(department);
        }

        [HttpPost]
        public async Task<ActionResult<DepartmentDto>>
            AddDepartment(AddDepartmentDto dto)
        {
            try
            {
                var department =
                    await _departmentService.AddDepartmentAsync(dto);

                return CreatedAtAction(
                    nameof(GetDepartment),
                    new { id = department.DepartmentId },
                    department);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult>
            UpdateDepartment(
                int id,
                UpdateDepartmentDto dto)
        {
            try
            {
                var result =
                    await _departmentService
                        .UpdateDepartmentAsync(id, dto);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult>
            DeleteDepartment(int id)
        {
            try
            {
                var result =
                    await _departmentService
                        .DeleteDepartmentAsync(id);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}