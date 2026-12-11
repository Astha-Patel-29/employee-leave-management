namespace EmployeeLeaveManagementAPI.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime Date { get; set; }

        public string Type { get; set; } = "Present";

        public Employee? Employee { get; set; }
    }
}