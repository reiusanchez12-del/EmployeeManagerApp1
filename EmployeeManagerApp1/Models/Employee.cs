using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagerApp1.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public required string FullName { get; set; }

        [Required]
        public required string Department { get; set; }

        [Range(1, 1000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        //New Business Logic for Testing
        public decimal CalculateAnnualBonus()
        {
            if (Salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }
            //Bonus is 10% of the salary
            return Salary * 0.10m; 
        }

    }
}
