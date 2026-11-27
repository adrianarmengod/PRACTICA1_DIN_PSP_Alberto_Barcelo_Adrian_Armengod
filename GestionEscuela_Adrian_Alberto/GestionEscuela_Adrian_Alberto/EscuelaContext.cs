using Microsoft.EntityFrameworkCore;

namespace GestionEscuela_Adrian_Alberto
{
    public class EscuelaContext : DbContext
    {
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Asignatura> Asignaturas { get; set; }
        public DbSet<Nota> Notas { get; set; }
        public DbSet<Informe> Informes { get; set; }

        // Conexión con XAMPP: usuario root y SIN contraseña.
        // Si vuestro MySQL tiene contraseña, ponedla en password=...
        private const string CadenaConexion = "server=127.0.0.1;port=3306;database=escuela;user=root;password=";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            // AutoDetect pregunta al servidor qué versión es (XAMPP trae MariaDB, otros traen MySQL)
            => optionsBuilder.UseMySql(CadenaConexion, ServerVersion.AutoDetect(CadenaConexion));

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // La tabla notas tiene clave primaria compuesta
            modelBuilder.Entity<Nota>().HasKey(n => new { n.AlumnoId, n.AsignaturaId, n.Evaluacion });
        }
    }
}
