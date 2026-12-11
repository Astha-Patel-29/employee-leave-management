using EmployeeLeaveManagementAPI.DTOs.Leave;
using EmployeeLeaveManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        // Employee/Admin: Apply for leave
        [HttpPost]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<ActionResult<LeaveDto>> ApplyLeave(
            AddLeaveDto addLeaveDto)
        {
            try
            {
                var leave = await _leaveService.ApplyLeaveAsync(addLeaveDto);

                return CreatedAtAction(
                    nameof(GetLeaveById),
                    new { id = leave.LeaveId },
                    leave);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Admin: Get all leave requests
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<LeaveDto>>> GetAllLeaves()
        {
            var leaves = await _leaveService.GetAllLeavesAsync();

            return Ok(leaves);
        }

        // Employee/Admin: Get leave by ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<ActionResult<LeaveDto>> GetLeaveById(int id)
        {
            var leave = await _leaveService.GetLeaveByIdAsync(id);

            if (leave == null)
            {
                return NotFound();
            }

            return Ok(leave);
        }

        // Employee/Admin: Get employee's leave history
        [HttpGet("employee/{employeeId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<LeaveDto>>> GetEmployeeLeaves(
            int employeeId)
        {
            var leaves = await _leaveService
                .GetEmployeeLeavesAsync(employeeId);

            return Ok(leaves);
        }

        // Admin: Approve or Reject leave
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateLeaveStatus(
            int id,
            UpdateLeaveStatusDto updateLeaveStatusDto)
        {
            try
            {
                var result = await _leaveService.UpdateLeaveStatusAsync(
                    id,
                    updateLeaveStatusDto);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Admin: Delete leave
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteLeave(int id)
        {
            var result = await _leaveService.DeleteLeaveAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        // Employee: Get only logged-in employee's leave history
        [HttpGet("my-leaves")]
        [Authorize(Roles = "Employee")]
        public async Task<ActionResult<List<LeaveDto>>> GetMyLeaves()
        {
            var employeeIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                return Unauthorized(new { message = "Employee ID not found in token." });
            }

            var leaves = await _leaveService.GetEmployeeLeavesAsync(employeeId);

            return Ok(leaves);
        }

        // Employee: Cancel own pending leave
        [HttpDelete("{id}/cancel")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> CancelLeave(int id)
        {
            var employeeIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                return Unauthorized(new
                {
                    message = "Employee ID not found in token."
                });
            }

            var result = await _leaveService.CancelLeaveAsync(
                id,
                employeeId);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Leave cannot be cancelled. It may not belong to you or may not be pending."
                });
            }

            return NoContent();
        }
    }
}