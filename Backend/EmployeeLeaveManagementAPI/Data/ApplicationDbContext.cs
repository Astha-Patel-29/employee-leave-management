using EmployeeLeaveManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Employee table
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Leave> Leaves { get; set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<Department> Departments { get; set; }
    }
}