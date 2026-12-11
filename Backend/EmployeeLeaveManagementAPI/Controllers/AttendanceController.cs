using EmployeeLeaveManagementAPI.DTOs.Attendance;
using EmployeeLeaveManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Employee")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(
            IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        // Employee: Mark present today
        [HttpPost("mark-present")]
        public async Task<ActionResult<AttendanceDto>>
            MarkPresent()
        {
            var employeeIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(
                employeeIdClaim,
                out int employeeId))
            {
                return Unauthorized(new
                {
                    message = "Employee ID not found in token."
                });
            }

            try
            {
                var attendance =
                    await _attendanceService
                        .MarkPresentAsync(employeeId);

                return Ok(attendance);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // Employee: Get logged-in employee's attendance
        [HttpGet("my-attendance")]
        public async Task<ActionResult<List<AttendanceDto>>>
            GetMyAttendance()
        {
            var employeeIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(
                employeeIdClaim,
                out int employeeId))
            {
                return Unauthorized(new
                {
                    message = "Employee ID not found in token."
                });
            }

            var attendance =
                await _attendanceService
                    .GetMyAttendanceAsync(employeeId);

            return Ok(attendance);
        }
    }
}