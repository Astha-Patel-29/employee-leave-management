using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementAPI.DTOs.Leave
{
    public class AddLeaveDto
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public string LeaveType { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}