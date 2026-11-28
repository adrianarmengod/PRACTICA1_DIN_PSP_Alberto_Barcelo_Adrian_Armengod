using Microsoft.EntityFrameworkCore;

namespace GestionEscuela_Adrian_Alberto.Models
{
    // Clase que representa la base de datos escuela (Entity Framework)
    public class EscuelaContext : DbContext
    {
        // Cada DbSet es una tabla de la base de datos
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Asignatura> Asignaturas { get; set; }
        public DbSet<Nota> Notas { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Informe> Informes { get; set; }

        // Conexión a MySQL (cada uno pone su contraseña)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseMySQL("server=localhost;database=escuela;user=root;password=1234");

        // Configuración de las tablas
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // La tabla notas tiene una clave primaria compuesta
            modelBuilder.Entity<Nota>().HasKey(n => new { n.AlumnoId, n.AsignaturaId, n.Evaluacion });

            // La fecha de nacimiento se guarda como tipo date
            modelBuilder.Entity<Alumno>(entity =>
            {
                entity.Property(e => e.FechaNacimiento).HasColumnType("date");
            });
        }
    }
}
