using Microsoft.EntityFrameworkCore;
using UniversidadIA.Models;

namespace UniversidadIA.Data
{
    // DbContext principal de la aplicación
    public class UniversidadContext : DbContext
    {
        public UniversidadContext(DbContextOptions<UniversidadContext> options)
            : base(options) { }

        // Tablas de la base de datos
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Docente> Docentes { get; set; }
        public DbSet<Horario> Horarios { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Índice único en Codigo de Estudiante
            modelBuilder.Entity<Estudiante>()
                .HasIndex(e => e.Codigo)
                .IsUnique();

            // Relación Matricula → Estudiante
            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Estudiante)
                .WithMany(e => e.Matriculas)
                .HasForeignKey(m => m.EstudianteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Matricula → Curso
            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Curso)
                .WithMany(c => c.Matriculas)
                .HasForeignKey(m => m.CursoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Horario → Curso
            modelBuilder.Entity<Horario>()
                .HasOne(h => h.Curso)
                .WithMany(c => c.Horarios)
                .HasForeignKey(h => h.CursoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Datos semilla - Cursos
            modelBuilder.Entity<Curso>().HasData(
                new Curso { Id = 1, Nombre = "Plataformas para el Desarrollo de Aplicaciones", Docente = "Mtro. Ing. Luis Alvaro Monzón Condori", Horario = "Lunes 08:00 AM", Aula = "LAB-01", Creditos = 4, Ciclo = "VIII" },
                new Curso { Id = 2, Nombre = "Arquitectura Orientada a Servicios", Docente = "Ing. Ana Torres", Horario = "Martes 10:00 AM", Aula = "LAB-02", Creditos = 3, Ciclo = "VII" },
                new Curso { Id = 3, Nombre = "Desarrollo de Software I", Docente = "Ing. Carlos Mendoza", Horario = "Miércoles 08:00 AM", Aula = "LAB-03", Creditos = 4, Ciclo = "IV" },
                new Curso { Id = 4, Nombre = "Desarrollo de Software II", Docente = "Ing. Rosa Quispe", Horario = "Jueves 14:00 PM", Aula = "LAB-01", Creditos = 4, Ciclo = "V" },
                new Curso { Id = 5, Nombre = "Base de Datos Avanzado", Docente = "Ing. Miguel Flores", Horario = "Viernes 16:00 PM", Aula = "LAB-02", Creditos = 3, Ciclo = "VI" }
            );

            // Datos semilla - Docentes
            modelBuilder.Entity<Docente>().HasData(
                new Docente { Id = 1, Nombre = "Mtro. Ing. Luis Alvaro Monzón Condori", Especialidad = "Plataformas y DevOps", Correo = "lmonzon@uandina.edu.pe", Telefono = "984001001", Grado = "Maestro", Activo = true },
                new Docente { Id = 2, Nombre = "Ing. Ana Torres", Especialidad = "Arquitectura de Software", Correo = "atorres@uandina.edu.pe", Telefono = "984001002", Grado = "Licenciada", Activo = true },
                new Docente { Id = 3, Nombre = "Ing. Carlos Mendoza", Especialidad = "Desarrollo de Software", Correo = "cmendoza@uandina.edu.pe", Telefono = "984001003", Grado = "Licenciado", Activo = true }
            );
        }
    }
}
