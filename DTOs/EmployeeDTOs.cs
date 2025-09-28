using System.ComponentModel.DataAnnotations;

namespace EmployeeManagment.DTOs
{
    public class CreateEmployeeDTO
    {
        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public int DepartmentID { get; set; }
    }
}
