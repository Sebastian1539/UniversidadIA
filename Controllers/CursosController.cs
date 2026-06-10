using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversidadIA.Data;
using UniversidadIA.Models;

namespace UniversidadIA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly UniversidadContext _context;
        private readonly ILogger<CursosController> _logger;

        public CursosController(UniversidadContext context, ILogger<CursosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/cursos
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _logger.LogInformation("Consultando lista de cursos");
            var cursos = await _context.Cursos.ToListAsync();
            return Ok(cursos);
        }

        // GET: api/cursos/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Consultando curso con Id: {Id}", id);
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null)
            {
                _logger.LogWarning("Curso con Id {Id} no encontrado", id);
                return NotFound(new { mensaje = $"Curso con Id {id} no encontrado" });
            }
            return Ok(curso);
        }

        // POST: api/cursos
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Curso curso)
        {
            _logger.LogInformation("Registrando curso: {Nombre}", curso.Nombre);
            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = curso.Id }, curso);
        }

        // PUT: api/cursos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Curso curso)
        {
            if (id != curso.Id)
                return BadRequest(new { mensaje = "El Id del curso no coincide" });

            _logger.LogInformation("Actualizando curso Id: {Id}", id);
            _context.Entry(curso).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Cursos.Any(c => c.Id == id))
                    return NotFound(new { mensaje = $"Curso con Id {id} no encontrado" });
                throw;
            }
            return Ok(curso);
        }

        // DELETE: api/cursos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null)
                return NotFound(new { mensaje = $"Curso con Id {id} no encontrado" });

            _logger.LogInformation("Eliminando curso Id: {Id}", id);
            _context.Cursos.Remove(curso);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = $"Curso '{curso.Nombre}' eliminado correctamente" });
        }

        // GET: api/cursos/estadisticas
        [HttpGet("estadisticas")]
        public async Task<IActionResult> Estadisticas()
        {
            _logger.LogInformation("Generando estadísticas de cursos");
            var cursos = await _context.Cursos.ToListAsync();
            var estadisticas = new
            {
                TotalCursos       = cursos.Count,
                PromedioCreditos  = cursos.Any() ? cursos.Average(c => c.Creditos) : 0,
                CursosPorCiclo    = cursos.GroupBy(c => c.Ciclo)
                                          .Select(g => new { Ciclo = g.Key, Cantidad = g.Count() })
            };
            return Ok(estadisticas);
        }
    }
}
