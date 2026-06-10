using System.ComponentModel.DataAnnotations;

namespace UniversidadIA.Models
{
    // Modelo que representa un docente universitario
    public class Docente
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Especialidad { get; set; } = string.Empty;

        [MaxLength(100)]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Grado { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}
