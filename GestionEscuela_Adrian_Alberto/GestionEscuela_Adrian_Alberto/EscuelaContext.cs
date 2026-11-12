using Microsoft.EntityFrameworkCore;

namespace GestionEscuela_Adrian_Alberto
{
    public class EscuelaContext : DbContext
    {
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Asignatura> Asignaturas { get; set; }
        public DbSet<Nota> Notas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseMySql("server=localhost;database=escuela;user=root;password=1234",
                Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.4.0-mysql"));

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Nota>().HasKey(n => new { n.AlumnoId, n.AsignaturaId, n.Evaluacion });
        }
    }
}
