using System.ComponentModel.DataAnnotations;

namespace UniversidadIA.Models
{
    // Modelo que representa un estudiante universitario
    public class Estudiante
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Carrera { get; set; } = string.Empty;

        public int Semestre { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Telefono { get; set; } = string.Empty;

        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        public bool Activo { get; set; } = true;

        // Relaciones
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}
