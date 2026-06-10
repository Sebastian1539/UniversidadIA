using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversidadIA.Models
{
    // Modelo que representa el horario de un curso
    public class Horario
    {
        public int Id { get; set; }

        [ForeignKey("Curso")]
        public int CursoId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Dia { get; set; } = string.Empty;  // Lunes, Martes, etc.

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        [MaxLength(50)]
        public string Aula { get; set; } = string.Empty;

        // Navegación
        public Curso? Curso { get; set; }
    }
}
