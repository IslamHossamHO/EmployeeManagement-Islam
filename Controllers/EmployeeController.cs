using EmployeeManagment.Data;
using EmployeeManagment.DTOs;
using EmployeeManagment.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public EmployeeController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public IActionResult GetEmployees()
        {
            return Ok(_appDbContext.Employees.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            var emp = _appDbContext.Employees.Find(id);
            if(emp != null)
            {
                return Ok(emp);
            }
            return NotFound();
        }

        [HttpPost]

        public IActionResult CreateEmployee([FromBody] CreateEmployeeDTO dto)
        {
            var emp = new Employee()
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                DepartmentID = dto.DepartmentID,
            };
            _appDbContext.Employees.Add(emp);
            _appDbContext.SaveChanges();
            return Ok(emp);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id ,[FromBody] CreateEmployeeDTO dto)
        {
            var emp = _appDbContext.Employees.Find(id);

            emp.Name = dto.Name;
            emp.Email = dto.Email;
            emp.PhoneNumber = dto.PhoneNumber;
            emp.DepartmentID = dto.DepartmentID;

            _appDbContext.Employees.Update(emp);
            _appDbContext.SaveChanges();
            return Ok(emp);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = _appDbContext.Employees.Find(id);
            if(emp != null)
            {
                _appDbContext.Employees.Remove(emp);
                _appDbContext.SaveChanges();
                return Ok(emp);
            }
            return NotFound();
        }

    }
}
