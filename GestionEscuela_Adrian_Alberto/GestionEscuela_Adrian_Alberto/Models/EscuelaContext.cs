using Microsoft.EntityFrameworkCore;

namespace GestionEscuela_Adrian_Alberto.Models
{
    public class EscuelaContext : DbContext
    {
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Asignatura> Asignaturas { get; set; }
        public DbSet<Nota> Notas { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Informe> Informes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseMySQL("server=localhost;database=escuela;user=root;password=1234");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Nota>().HasKey(n => new { n.AlumnoId, n.AsignaturaId, n.Evaluacion });

            modelBuilder.Entity<Alumno>(entity =>
            {
                entity.Property(e => e.FechaNacimiento).HasColumnType("date");
            });
        }
    }
}
