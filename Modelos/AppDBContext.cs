using Microsoft.EntityFrameworkCore;

namespace RegistroPersonas.Modelos
{
    public class AppDBContext : DbContext
    {
        public DbSet<RegistroPersonas.Modelos.Empleado> Empleado { get; set; } = default!;
        public DbSet<RegistroPersonas.Modelos.Estudiante> Estudiante { get; set; } = default!;
        public DbSet<RegistroPersonas.Modelos.Profesor> Profesor { get; set; } = default!;
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        public DbSet<ARS> Ars { get; set; } = default!;
        public DbSet<AFP> Afps { get; set; } = default!;
        public DbSet<Religion> Religiones { get; set; } = default!;
        public DbSet<Departamento> Departamentos { get; set; } = default!;
        public DbSet<Nacionalidad> Nacionalidades { get; set; } = default!;
        public DbSet<Ocupacion> Ocupaciones { get; set; } = default!;
        public DbSet<GradoAcademico> GradosAcademicos { get; set; } = default!;
        public DbSet<Facultad> Facultades { get; set; } = default!;
        public DbSet<Carrera> Carreras { get; set; } = default!;
    }
}
