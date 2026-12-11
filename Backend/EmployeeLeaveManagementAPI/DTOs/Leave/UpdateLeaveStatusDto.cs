using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementAPI.DTOs.Leave
{
    public class UpdateLeaveStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}