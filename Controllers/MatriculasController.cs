using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversidadIA.Data;
using UniversidadIA.Models;

namespace UniversidadIA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatriculasController : ControllerBase
    {
        private readonly UniversidadContext _context;
        private readonly ILogger<MatriculasController> _logger;

        public MatriculasController(UniversidadContext context, ILogger<MatriculasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/matriculas
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _logger.LogInformation("Consultando lista de matrículas");
            var matriculas = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .ToListAsync();
            return Ok(matriculas);
        }

        // GET: api/matriculas/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Consultando matrícula Id: {Id}", id);
            var matricula = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (matricula == null)
            {
                _logger.LogWarning("Matrícula Id {Id} no encontrada", id);
                return NotFound(new { mensaje = $"Matrícula con Id {id} no encontrada" });
            }
            return Ok(matricula);
        }

        // GET: api/matriculas/estudiante/{estudianteId}
        [HttpGet("estudiante/{estudianteId}")]
        public async Task<IActionResult> GetByEstudiante(int estudianteId)
        {
            _logger.LogInformation("Consultando matrículas del estudiante Id: {EstudianteId}", estudianteId);
            var matriculas = await _context.Matriculas
                .Include(m => m.Curso)
                .Where(m => m.EstudianteId == estudianteId)
                .ToListAsync();
            return Ok(matriculas);
        }

        // POST: api/matriculas
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Matricula matricula)
        {
            // Verificar que no exista matrícula duplicada
            var existe = await _context.Matriculas.AnyAsync(m =>
                m.EstudianteId == matricula.EstudianteId &&
                m.CursoId == matricula.CursoId &&
                m.Semestre == matricula.Semestre &&
                m.Estado == "Activa");

            if (existe)
            {
                _logger.LogWarning("Matrícula duplicada para estudiante {EstId} en curso {CurId}",
                    matricula.EstudianteId, matricula.CursoId);
                return BadRequest(new { mensaje = "El estudiante ya está matriculado en este curso para el semestre indicado" });
            }

            _logger.LogInformation("Registrando matrícula: Estudiante {EstId} - Curso {CurId}",
                matricula.EstudianteId, matricula.CursoId);

            matricula.FechaMatricula = DateTime.Now;
            _context.Matriculas.Add(matricula);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = matricula.Id }, matricula);
        }

        // PUT: api/matriculas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Matricula matricula)
        {
            if (id != matricula.Id)
                return BadRequest(new { mensaje = "El Id de la matrícula no coincide" });

            _context.Entry(matricula).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Matriculas.Any(m => m.Id == id))
                    return NotFound(new { mensaje = $"Matrícula con Id {id} no encontrada" });
                throw;
            }
            return Ok(matricula);
        }

        // DELETE: api/matriculas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var matricula = await _context.Matriculas.FindAsync(id);
            if (matricula == null)
                return NotFound(new { mensaje = $"Matrícula con Id {id} no encontrada" });

            matricula.Estado = "Retirada";
            await _context.SaveChangesAsync();
            _logger.LogInformation("Matrícula Id {Id} retirada", id);
            return Ok(new { mensaje = $"Matrícula Id {id} retirada correctamente" });
        }

        // GET: api/matriculas/estadisticas
        [HttpGet("estadisticas")]
        public async Task<IActionResult> Estadisticas()
        {
            _logger.LogInformation("Generando estadísticas de matrículas");
            var total      = await _context.Matriculas.CountAsync();
            var activas    = await _context.Matriculas.CountAsync(m => m.Estado == "Activa");
            var retiradas  = await _context.Matriculas.CountAsync(m => m.Estado == "Retirada");
            var aprobadas  = await _context.Matriculas.CountAsync(m => m.Estado == "Aprobada");
            return Ok(new { Total = total, Activas = activas, Retiradas = retiradas, Aprobadas = aprobadas });
        }
    }
}
