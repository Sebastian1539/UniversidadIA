using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversidadIA.Data;
using UniversidadIA.Models;

namespace UniversidadIA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocentesController : ControllerBase
    {
        private readonly UniversidadContext _context;
        private readonly ILogger<DocentesController> _logger;

        public DocentesController(UniversidadContext context, ILogger<DocentesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/docentes
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _logger.LogInformation("Consultando lista de docentes");
            var docentes = await _context.Docentes.Where(d => d.Activo).ToListAsync();
            return Ok(docentes);
        }

        // GET: api/docentes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Consultando docente Id: {Id}", id);
            var docente = await _context.Docentes.FindAsync(id);
            if (docente == null)
            {
                _logger.LogWarning("Docente Id {Id} no encontrado", id);
                return NotFound(new { mensaje = $"Docente con Id {id} no encontrado" });
            }
            return Ok(docente);
        }

        // POST: api/docentes
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Docente docente)
        {
            _logger.LogInformation("Registrando docente: {Nombre}", docente.Nombre);
            _context.Docentes.Add(docente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = docente.Id }, docente);
        }

        // PUT: api/docentes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Docente docente)
        {
            if (id != docente.Id)
                return BadRequest(new { mensaje = "El Id del docente no coincide" });

            _context.Entry(docente).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Docentes.Any(d => d.Id == id))
                    return NotFound(new { mensaje = $"Docente con Id {id} no encontrado" });
                throw;
            }
            return Ok(docente);
        }

        // DELETE: api/docentes/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var docente = await _context.Docentes.FindAsync(id);
            if (docente == null)
                return NotFound(new { mensaje = $"Docente con Id {id} no encontrado" });

            // Baja lógica
            docente.Activo = false;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Docente Id {Id} desactivado", id);
            return Ok(new { mensaje = $"Docente '{docente.Nombre}' desactivado" });
        }
    }
}
