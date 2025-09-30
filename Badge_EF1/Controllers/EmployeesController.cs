using Badge_EF1.Data;
using Badge_EF1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Badge_EF1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployeeId(int id)
        {
            var employee=await _context.Employees.FindAsync(id);
            if (employee == null) 
                return NotFound();
            return Ok(employee);
        }

        [HttpGet("filterbysalary")]
        public async Task<ActionResult<Employee>> FilterBySalary(decimal minsalary,decimal maxsalary)
        {
            var filteredEmployees=await _context.Employees
                .Where(e=>e.Salary>=minsalary && e.Salary<=maxsalary)
                .ToListAsync();
            return Ok(filteredEmployees);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> PostEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return Ok(employee);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Employee>> EditEmployee(int id,Employee employee)
        {
            if (id !=employee.Id)
            {
                return BadRequest("Employee ID Does not match the ID in the body");
            }
            var existingEmployee = await _context.Employees.FindAsync(id);
            if (existingEmployee == null)
                return NotFound();

            existingEmployee.Name = employee.Name;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.JoiningDate = employee.JoiningDate;

            await _context.SaveChangesAsync();
            return Ok(existingEmployee);

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Employee>> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if(employee == null)
                return NotFound();
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return Ok(employee);
        }

    }
}
