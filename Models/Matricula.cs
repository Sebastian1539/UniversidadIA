using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversidadIA.Models
{
    // Modelo que representa la matrícula de un estudiante en un curso
    public class Matricula
    {
        public int Id { get; set; }

        [ForeignKey("Estudiante")]
        public int EstudianteId { get; set; }

        [ForeignKey("Curso")]
        public int CursoId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Semestre { get; set; } = string.Empty;  // Ej: "2026-1"

        [MaxLength(20)]
        public string Estado { get; set; } = "Activa";  // Activa, Retirada, Aprobada

        public DateTime FechaMatricula { get; set; } = DateTime.Now;

        public decimal? NotaFinal { get; set; }

        // Navegación
        public Estudiante? Estudiante { get; set; }
        public Curso? Curso { get; set; }
    }
}
