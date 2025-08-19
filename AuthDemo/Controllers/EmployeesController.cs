using AuthDemo.Data;
using AuthDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EmployeesController(AppDbContext db) => _db = db;










        // GET /api/employees/{id} مع FLS
        [Authorize(Policy = "Employees.View")]
        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            var emp = _db.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            var dto = new EmployeeDto(
                emp.Name,
                User.HasClaim("Permission", "Employees.ViewSalary") ? emp.Salary : null,
                User.HasClaim("Permission", "Employees.ViewNotes") ? emp.Notes : null
            );

            return Ok(dto);
        }

        // PATCH /api/employees/{id} مع FLS
        [Authorize(Policy = "Employees.EditSalary")]
        [HttpPatch("{id}")]
        public IActionResult PatchEmployee(int id, EmployeePatchDto patch)
        {
            var emp = _db.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            // منع تعديل Salary بدون صلاحية
            if (patch.Salary.HasValue && !User.HasClaim("Permission", "Employees.EditSalary"))
                return Forbid();

            if (!string.IsNullOrEmpty(patch.Notes) && !User.HasClaim("Permission", "Employees.EditNotes"))
                return Forbid();

            if (patch.Salary.HasValue) emp.Salary = patch.Salary.Value;
            if (!string.IsNullOrEmpty(patch.Notes)) emp.Notes = patch.Notes;

            _db.SaveChanges();
            return Ok(emp);
        }
    }
}