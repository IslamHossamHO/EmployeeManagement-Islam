using System.ComponentModel.DataAnnotations;

namespace EmployeeManagment.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }

        public Employee? Employee { get; set; }
    }
}
