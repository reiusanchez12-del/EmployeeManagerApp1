using EmployeeManagerApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp1.Data
{
    public class ApplicationDbcontext : DbContext
    {
        public ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
    }
}