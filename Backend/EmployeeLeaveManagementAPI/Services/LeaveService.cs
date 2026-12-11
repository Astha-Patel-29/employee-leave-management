using EmployeeLeaveManagementAPI.DTOs.Leave;
using EmployeeLeaveManagementAPI.Models;
using EmployeeLeaveManagementAPI.Repositories.Interfaces;
using EmployeeLeaveManagementAPI.Services.Interfaces;

namespace EmployeeLeaveManagementAPI.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;

        public LeaveService(ILeaveRepository leaveRepository)
        {
            _leaveRepository = leaveRepository;
        }

        public async Task<LeaveDto> ApplyLeaveAsync(AddLeaveDto addLeaveDto)
        {
            if (addLeaveDto.StartDate.Date > addLeaveDto.EndDate.Date)
            {
                throw new ArgumentException(
                    "Start date cannot be after end date.");
            }

            var leave = new Leave
            {
                EmployeeId = addLeaveDto.EmployeeId,
                LeaveType = addLeaveDto.LeaveType,

                StartDate = DateTime.SpecifyKind(
    addLeaveDto.StartDate.Date,
    DateTimeKind.Utc),

                EndDate = DateTime.SpecifyKind(
    addLeaveDto.EndDate.Date,
    DateTimeKind.Utc),

                Reason = addLeaveDto.Reason,
                Status = "Pending",
                AppliedDate = DateTime.UtcNow
            };

            var createdLeave = await _leaveRepository.AddLeaveAsync(leave);

            return MapToDto(createdLeave);
        }

        public async Task<List<LeaveDto>> GetAllLeavesAsync()
        {
            var leaves = await _leaveRepository.GetAllLeavesAsync();

            return leaves.Select(MapToDto).ToList();
        }

        public async Task<LeaveDto?> GetLeaveByIdAsync(int id)
        {
            var leave = await _leaveRepository.GetLeaveByIdAsync(id);

            if (leave == null)
            {
                return null;
            }

            return MapToDto(leave);
        }

        public async Task<List<LeaveDto>> GetEmployeeLeavesAsync(int employeeId)
        {
            var leaves = await _leaveRepository
                .GetLeavesByEmployeeIdAsync(employeeId);

            return leaves.Select(MapToDto).ToList();
        }

        public async Task<bool> UpdateLeaveStatusAsync(
            int id,
            UpdateLeaveStatusDto updateLeaveStatusDto)
        {
            var leave = await _leaveRepository.GetLeaveByIdAsync(id);

            if (leave == null)
            {
                return false;
            }

            if (updateLeaveStatusDto.Status != "Approved" &&
                updateLeaveStatusDto.Status != "Rejected")
            {
                throw new ArgumentException(
                    "Status must be Approved or Rejected.");
            }

            leave.Status = updateLeaveStatusDto.Status;

            await _leaveRepository.UpdateLeaveAsync(leave);

            return true;
        }

        public async Task<bool> DeleteLeaveAsync(int id)
        {
            var leave = await _leaveRepository.GetLeaveByIdAsync(id);

            if (leave == null)
            {
                return false;
            }

            await _leaveRepository.DeleteLeaveAsync(leave);

            return true;
        }

        private static LeaveDto MapToDto(Leave leave)
        {
            return new LeaveDto
            {
                LeaveId = leave.LeaveId,
                EmployeeId = leave.EmployeeId,
                LeaveType = leave.LeaveType,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
                Reason = leave.Reason,
                Status = leave.Status,
                AppliedDate = leave.AppliedDate
            };
        }


        public async Task<bool> CancelLeaveAsync(int leaveId, int employeeId)
        {
            var leave = await _leaveRepository.GetLeaveByIdAsync(leaveId);

            if (leave == null)
            {
                return false;
            }

            // Employee can cancel only their own leave
            if (leave.EmployeeId != employeeId)
            {
                return false;
            }

            // Only Pending leave can be cancelled
            if (leave.Status != "Pending")
            {
                return false;
            }

            await _leaveRepository.DeleteLeaveAsync(leave);

            return true;
        }
    }
}