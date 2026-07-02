using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Controllers
{
   // [Authorize(Roles = "Admin,Employee")]
    [ApiController]
    [Route("api/[controller]")]
    public class SpecialtiesController : ControllerBase
    {
        private readonly CollegeDbContext _context;

        public SpecialtiesController(CollegeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var specialties = await _context.Specialties
                .OrderBy(s => s.Code)
                .ToListAsync();
            return Ok(specialties);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var specialty = await _context.Specialties.FindAsync(id);
            if (specialty == null)
                return NotFound($"Специальность с ID {id} не найдена");
            return Ok(specialty);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Specialty specialty)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Specialties.Add(specialty);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = specialty.Id }, specialty);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Specialty specialty)
        {
            if (id != specialty.Id)
                return BadRequest("ID не совпадают");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Entry(specialty).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(specialty);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var specialty = await _context.Specialties.FindAsync(id);
            if (specialty == null)
                return NotFound($"Специальность с ID {id} не найдена");

            _context.Specialties.Remove(specialty);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}