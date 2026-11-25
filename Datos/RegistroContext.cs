using Microsoft.EntityFrameworkCore;
using RegistroPersonas.Modelos;

namespace RegistroPersonas.Datos;

public sealed class RegistroContext(DbContextOptions<RegistroContext> options) : DbContext(options)
{
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Profesor> Profesores => Set<Profesor>();
    public DbSet<Empleado> Empleados => Set<Empleado>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var registro = model.Entity<Registro>();
        registro.UseTpcMappingStrategy();
        registro.HasQueryFilter(persona => !persona.Inactivo);
        registro.Property(persona => persona.Inactivo).HasDefaultValue(false).IsConcurrencyToken();
        registro.Property(persona => persona.FechaNacimiento).IsRequired();
        model.Entity<Estudiante>().ToTable("Estudiantes");
        model.Entity<Profesor>().ToTable("Profesores");
        model.Entity<Empleado>().ToTable("Empleados");
        model.ConfigureCatalogos();
    }
}


