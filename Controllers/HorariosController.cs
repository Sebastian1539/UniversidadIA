using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversidadIA.Data;
using UniversidadIA.Models;

namespace UniversidadIA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HorariosController : ControllerBase
    {
        private readonly UniversidadContext _context;
        private readonly ILogger<HorariosController> _logger;

        public HorariosController(UniversidadContext context, ILogger<HorariosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/horarios
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _logger.LogInformation("Consultando lista de horarios");
            var horarios = await _context.Horarios
                .Include(h => h.Curso)
                .ToListAsync();
            return Ok(horarios);
        }

        // GET: api/horarios/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Consultando horario Id: {Id}", id);
            var horario = await _context.Horarios
                .Include(h => h.Curso)
                .FirstOrDefaultAsync(h => h.Id == id);
            if (horario == null)
            {
                _logger.LogWarning("Horario Id {Id} no encontrado", id);
                return NotFound(new { mensaje = $"Horario con Id {id} no encontrado" });
            }
            return Ok(horario);
        }

        // GET: api/horarios/curso/{cursoId}
        [HttpGet("curso/{cursoId}")]
        public async Task<IActionResult> GetByCurso(int cursoId)
        {
            _logger.LogInformation("Consultando horarios del curso Id: {CursoId}", cursoId);
            var horarios = await _context.Horarios
                .Include(h => h.Curso)
                .Where(h => h.CursoId == cursoId)
                .ToListAsync();
            return Ok(horarios);
        }

        // POST: api/horarios
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Horario horario)
        {
            _logger.LogInformation("Registrando horario para curso Id: {CursoId}", horario.CursoId);
            _context.Horarios.Add(horario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = horario.Id }, horario);
        }

        // PUT: api/horarios/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Horario horario)
        {
            if (id != horario.Id)
                return BadRequest(new { mensaje = "El Id del horario no coincide" });

            _context.Entry(horario).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Horarios.Any(h => h.Id == id))
                    return NotFound(new { mensaje = $"Horario con Id {id} no encontrado" });
                throw;
            }
            return Ok(horario);
        }

        // DELETE: api/horarios/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var horario = await _context.Horarios.FindAsync(id);
            if (horario == null)
                return NotFound(new { mensaje = $"Horario con Id {id} no encontrado" });

            _context.Horarios.Remove(horario);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Horario Id {Id} eliminado", id);
            return Ok(new { mensaje = $"Horario Id {id} eliminado correctamente" });
        }
    }
}
