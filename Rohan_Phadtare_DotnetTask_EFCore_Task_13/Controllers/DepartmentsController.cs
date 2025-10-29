using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rohan_Phadtare_DotnetTask_EFCore_Task_13.Data;
using Rohan_Phadtare_DotnetTask_EFCore_Task_13.Models;

namespace Rohan_Phadtare_DotnetTask_EFCore_Task_13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
       
        private readonly ApplicationDbContext _context;

        public DepartmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Departments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments()
        {
          
           return await _context.Departments.Include(d=>d.Employees).ToListAsync();
        }

        // GET: api/Departments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetDepartment(int id)
        {
          


            var departments= await _context.Departments.Include(e=>e.Employees).FirstOrDefaultAsync(e=>e.DepartmentId==id);
            if (departments == null)
            {
                return NotFound();
            }
            return departments;
        }

        // POST: api/Departments
        [HttpPost]
        public async Task<ActionResult<Department>> PostDepartment(Department department)
        {
          


            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetDepartment",new {id=department.DepartmentId},department);
        }

        // PUT: api/Departments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDepartment(int id, Department department)
        {
            if (id != department.DepartmentId)
            {
                return BadRequest("ID mismatch");
            }

            var existingDepartment = await _context.Departments.FindAsync(id);
            if (existingDepartment == null)
            {
                return NotFound("Department not found");
            }

            // Check if the name is actually different
            if (existingDepartment.DepartmentName == department.DepartmentName)
            {
                return Ok("No changes detected");
            }

            // Update the property
            existingDepartment.DepartmentName = department.DepartmentName;

            // DEBUG: Check if EF Core detects the change
            var entry = _context.Entry(existingDepartment);
            Console.WriteLine($"State: {entry.State}");
            Console.WriteLine($"Is Modified: {entry.Property(d => d.DepartmentName).IsModified}");

            // Force the property as modified
            entry.Property(d => d.DepartmentName).IsModified = true;

            try
            {
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"Rows affected: {result}");

                if (result == 0)
                {
                    return StatusCode(500, "No changes were saved to database");
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartmentExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }

            return NoContent();
        }

        // DELETE: api/Departments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            

           var departments= await _context.Departments.Include(e=>e.Employees).FirstOrDefaultAsync(e=>e.DepartmentId==id);
            if (departments == null)
            {
                return NotFound();
            }
            if (departments.Employees.Any())
            {
                return BadRequest("Cannot delete department because it has associated employees. Please delete or reassign employees first.");
            }

            _context.Departments.Remove(departments);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool DepartmentExists(int id)
        {
        
            return _context.Departments.Any(e=>e.DepartmentId==id);
        }
    }
}