using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Jayati_OneToMany_WebAPI.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        // Navigation property (One-to-Many)
        public ICollection<Employee> Employees { get; set; }
    }
}
