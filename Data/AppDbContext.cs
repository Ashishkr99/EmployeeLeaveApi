using System.Collections.Generic;
using EmployeeLeaveApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
