using CRUD_API_APP.Data;
using CRUD_API_APP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_API_APP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments()
        {
            return await _context.Department.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetDepartment(int id)
        {
            var dept = await _context.Department.FindAsync(id);

            if (dept == null)
                return NotFound();

            return Ok(dept);
        }



        [HttpPost]
        public async Task<ActionResult<Department>> AddDepartment(Department dept)
        {
            _context.Department.Add(dept);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDepartment), new { id = dept.Id }, dept);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, Department dept)
        {
            if (id != dept.Id) return BadRequest();
            _context.Entry(dept).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Department.Any(e => e.Id == id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var dept = await _context.Department.FindAsync(id);
            if (dept == null) return NotFound();
            _context.Department.Remove(dept);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
