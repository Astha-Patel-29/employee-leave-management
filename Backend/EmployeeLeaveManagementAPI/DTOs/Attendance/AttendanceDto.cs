namespace EmployeeLeaveManagementAPI.DTOs.Attendance
{
    public class AttendanceDto
    {
        public int AttendanceId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime Date { get; set; }

        public string Type { get; set; } = string.Empty;
    }
}