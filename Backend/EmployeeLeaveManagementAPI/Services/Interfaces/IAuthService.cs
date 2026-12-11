using EmployeeLeaveManagementAPI.Authentication.DTOs;

namespace EmployeeLeaveManagementAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
    }
}