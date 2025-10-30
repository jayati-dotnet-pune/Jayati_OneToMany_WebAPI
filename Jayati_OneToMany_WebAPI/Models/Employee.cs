using Jayati_OneToMany_WebAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Jayati_OneToMany_WebAPI.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        public string EmployeeName { get; set; }

        // Foreign Key
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        // Navigation property
        public Department Department { get; set; }
    }
}
