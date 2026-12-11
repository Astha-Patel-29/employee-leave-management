namespace EmployeeLeaveManagementAPI.Services.Security
{
    public interface IJwtService
    {
        string GenerateToken(int employeeId, string email, string role, string fullName);
    }
}