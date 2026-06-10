using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversidadIA.Data;
using UniversidadIA.Models;

namespace UniversidadIA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudiantesController : ControllerBase
    {
        private readonly UniversidadContext _context;
        private readonly ILogger<EstudiantesController> _logger;

        public EstudiantesController(UniversidadContext context, ILogger<EstudiantesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/estudiantes
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _logger.LogInformation("Consultando lista de estudiantes");
            var estudiantes = await _context.Estudiantes
                .Where(e => e.Activo)
                .ToListAsync();
            return Ok(estudiantes);
        }

        // GET: api/estudiantes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Consultando estudiante Id: {Id}", id);
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
            {
                _logger.LogWarning("Estudiante Id {Id} no encontrado", id);
                return NotFound(new { mensaje = $"Estudiante con Id {id} no encontrado" });
            }
            return Ok(estudiante);
        }

        // GET: api/estudiantes/codigo/{codigo}
        [HttpGet("codigo/{codigo}")]
        public async Task<IActionResult> GetByCodigo(string codigo)
        {
            _logger.LogInformation("Consultando estudiante con código: {Codigo}", codigo);
            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.Codigo == codigo);
            if (estudiante == null)
                return NotFound(new { mensaje = $"Estudiante con código {codigo} no encontrado" });
            return Ok(estudiante);
        }

        // POST: api/estudiantes
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Estudiante estudiante)
        {
            _logger.LogInformation("Registrando estudiante: {Nombre}", estudiante.Nombre);
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = estudiante.Id }, estudiante);
        }

        // PUT: api/estudiantes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Estudiante estudiante)
        {
            if (id != estudiante.Id)
                return BadRequest(new { mensaje = "El Id del estudiante no coincide" });

            _context.Entry(estudiante).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Estudiantes.Any(e => e.Id == id))
                    return NotFound(new { mensaje = $"Estudiante con Id {id} no encontrado" });
                throw;
            }
            return Ok(estudiante);
        }

        // DELETE: api/estudiantes/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
                return NotFound(new { mensaje = $"Estudiante con Id {id} no encontrado" });

            // Baja lógica
            estudiante.Activo = false;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Estudiante Id {Id} desactivado", id);
            return Ok(new { mensaje = $"Estudiante '{estudiante.Nombre}' desactivado" });
        }
    }
}
