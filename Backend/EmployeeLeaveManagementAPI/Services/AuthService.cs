using EmployeeLeaveManagementAPI.Authentication.DTOs;
using EmployeeLeaveManagementAPI.Repositories.Interfaces;
using EmployeeLeaveManagementAPI.Services.Security;
using EmployeeLeaveManagementAPI.Services.Interfaces;

namespace EmployeeLeaveManagementAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _jwtService;

        public AuthService(
            IEmployeeRepository employeeRepository,
            IPasswordService passwordService,
            IJwtService jwtService)
        {
            _employeeRepository = employeeRepository;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
        {
            // Find employee using email
            var employee = await _employeeRepository
                .GetEmployeeByEmailAsync(loginDto.Email);

            // Employee not found
            if (employee == null)
            {
                return null;
            }

            // Check password
            var passwordIsCorrect = _passwordService.VerifyPassword(
                loginDto.Password,
                employee.Password);

            // Wrong password
            if (!passwordIsCorrect)
            {
                return null;
            }

            // Create full name
            var fullName = $"{employee.FirstName} {employee.LastName}";

            // Generate JWT token
            var token = _jwtService.GenerateToken(
                employee.EmployeeId,
                employee.Email,
                employee.Role,
                fullName);

            // Return login response
            return new LoginResponseDto
            {
                Token = token,
                Role = employee.Role,
                FullName = fullName
            };
        }
    }
}