using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementAPI.DTOs.Department
{
    public class AddDepartmentDto
    {
        [Required]
        [MaxLength(100)]
        public string DepartmentName { get; set; } = string.Empty;
    }
}