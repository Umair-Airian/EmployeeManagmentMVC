
using EmployeeManagmentMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementMVC.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
