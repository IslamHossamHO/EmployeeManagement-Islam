using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagment.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string PhoneNumber { get; set; }

        [EmailAddress]
        public required string Email { get; set; }

        public required int DepartmentID { get; set; }

        public IList<Project> Projects { get; set; }

        [ForeignKey("DepartmentID")]
        public Department Department { get; set; }
        public Contract Contract { get; set; }
    }
}
