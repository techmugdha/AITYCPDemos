using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _11Demo_CRUD_EF_WebAPIs.Models;
using Microsoft.AspNetCore.Cors;

[Route("api/[controller]")] // /api/Emps
[ApiController]
[EnableCors(PolicyName ="AllowAll")]
public class EmpsController : ControllerBase
{
    private readonly YCPDbContext _context;
    public EmpsController(YCPDbContext context)
    {
        _context = context;
    }

    // GET: api/Emp
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Emp>>> GetEmp()
    
    {
        return await _context.emps.ToListAsync();
    }

    // GET: api/Emp/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Emp>> GetEmp(int id)
    {
        var emp = await _context.emps.FindAsync(id);

        if (emp == null)
        {
            return NotFound();
        }

        return emp;
    }

    // PUT: api/Emp/5
    
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEmp(int? id, Emp emp)
    {
        if (id != emp.Id)
        {
            return BadRequest();
        }

        _context.Entry(emp).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmpExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Emp
    
    [HttpPost]
    public async Task<ActionResult<Emp>> PostEmp(Emp emp)
    {
        _context.emps.Add(emp);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetEmp", new { id = emp.Id }, emp);
    }

    // DELETE: api/Emp/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmp(int? id)
    {
        var emp = await _context.emps.FindAsync(id);
        if (emp == null)
        {
            return NotFound();
        }

        _context.emps.Remove(emp);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EmpExists(int? id)
    {
        return _context.emps.Any(e => e.Id == id);
    }
}
