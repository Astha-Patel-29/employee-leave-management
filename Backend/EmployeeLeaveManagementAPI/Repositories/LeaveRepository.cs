using EmployeeLeaveManagementAPI.Data;
using EmployeeLeaveManagementAPI.Models;
using EmployeeLeaveManagementAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementAPI.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Leave> AddLeaveAsync(Leave leave)
        {
            _context.Leaves.Add(leave);

            await _context.SaveChangesAsync();

            return leave;
        }

        public async Task<List<Leave>> GetAllLeavesAsync()
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .ToListAsync();
        }

        public async Task<Leave?> GetLeaveByIdAsync(int id)
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(l => l.LeaveId == id);
        }

        public async Task<List<Leave>> GetLeavesByEmployeeIdAsync(int employeeId)
        {
            return await _context.Leaves
                .Where(l => l.EmployeeId == employeeId)
                .Include(l => l.Employee)
                .ToListAsync();
        }

        public async Task UpdateLeaveAsync(Leave leave)
        {
            _context.Leaves.Update(leave);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteLeaveAsync(Leave leave)
        {
            _context.Leaves.Remove(leave);

            await _context.SaveChangesAsync();
        }
    }
}