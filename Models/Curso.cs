using System.ComponentModel.DataAnnotations;

namespace UniversidadIA.Models
{
    // Modelo que representa un curso universitario
    public class Curso
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Docente { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Horario { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Aula { get; set; } = string.Empty;

        public int Creditos { get; set; } = 3;

        [MaxLength(20)]
        public string Ciclo { get; set; } = string.Empty;

        // Relaciones
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
        public ICollection<Horario> Horarios { get; set; } = new List<Horario>();
    }
}
