using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosAPI.Data;
using ProductosAPI.Models;

namespace ProductosAPI.Controllers
{
    [Microsoft.AspNetCore.Mvc.Route("api/[Controller]")]
    [ApiController]
    public class AlumnosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlumnosController(AppDbContext context)
        {
            _context = context;
        }

        //GET api/alumnos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Alumno>>> GetAlumnos()
        {
            return await _context.Alumnos.Include(a => a.Materia).ToListAsync();
        }

        //GET api/alumnos/6
        [HttpGet("{id}")]
        public async Task<ActionResult<Alumno>> GetAlumno(int id)
        {
            var alumno = await _context.Alumnos.Include(a => a.Materia).FirstOrDefaultAsync(a => a.Id == id);

            if(alumno == null)
                return NotFound();
            return alumno;
        }

        //GET api/alumnos/materia/1
        [HttpGet("materia/{materiaId}")]
        public async Task<ActionResult<IEnumerable<Alumno>>> GetAlumnosPorMateria(int materiaId)
        {
            var materia = await _context.Materias.FindAsync(materiaId);
            if (materia == null)
                return NotFound();

            var alumnos = await _context.Alumnos
                .Where(a => a.MateriaId == materiaId)
                .Include(a => a.Materia)
                .ToListAsync();

            return alumnos;
        }

        //POST api/alumnos
        [HttpPost]
        public async Task<ActionResult<Alumno>> PostAlumno(Alumno alumno)
        {
            _context.Alumnos.Add(alumno);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAlumno), new { id = alumno.Id }, alumno);
        }

        //PUT api/alumnos/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAlumno(int id, Alumno alumno)
        {
            if(id != alumno.Id)
                return BadRequest();

            _context.Entry(alumno).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Alumnos.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }
            return NoContent();
        }

        //DELETE api/alumnos/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlumno(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null)
                return NotFound();

            _context.Alumnos.Remove(alumno);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
