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
    }
}
