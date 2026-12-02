using Microsoft.EntityFrameworkCore;
using EmployeeManagerApp1.Models; 

namespace EmployeeManagerApp1.Data
{
    public class ApplicationDbcontext : DbContext
    {
        public ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
