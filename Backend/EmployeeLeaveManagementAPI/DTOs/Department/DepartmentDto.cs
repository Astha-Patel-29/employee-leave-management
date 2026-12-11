namespace EmployeeLeaveManagementAPI.DTOs.Department
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        public int EmployeeCount { get; set; }
    }
}