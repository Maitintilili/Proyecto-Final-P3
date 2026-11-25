using Microsoft.EntityFrameworkCore;

namespace RegistroPersonas.Datos;

public sealed class EntradaCatalogo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public bool Inactivo { get; set; }
}

public static class Catalogos
{
    private static readonly Dictionary<string, (string Tabla, string[] Valores)> Datos = new()
    {
        ["GradoAcademico"] = ("tblGradosAcademicos", ["Licenciatura", "Ingeniería", "Maestría", "Doctorado"]),
        ["Ocupacion"] = ("tblOcupaciones", ["Abogacía", "Administración", "Contabilidad", "Docencia", "Enfermería", "Estudiante", "Informática", "Ingeniería", "Medicina", "Comercio"]),
        ["Nacionalidad"] = ("tblNacionalidades", ["Dominicana", "Haitiana", "Venezolana", "Colombiana", "Estadounidense", "Española", "Otra"]),
        ["Religion"] = ("tblReligiones", ["Católica", "Evangélica", "Adventista", "Otra", "Ninguna"]),
        ["Carrera"] = ("tblCarreras", ["Informática", "Medicina", "Derecho", "Contabilidad", "Educación Inicial", "Ingeniería Civil"]),
        ["Facultad"] = ("tblFacultades", ["Humanidades", "Ciencias", "Ciencias Económicas y Sociales", "Ciencias Jurídicas y Políticas", "Ingeniería y Arquitectura", "Ciencias de la Salud", "Ciencias Agronómicas y Veterinarias", "Artes", "Ciencias de la Educación"]),
        ["Departamento"] = ("tblDepartamentos", ["Admisiones", "Registro", "Biblioteca", "Recursos Humanos", "Tecnología", "Contabilidad"]),
        ["AFP"] = ("tblAFP", ["Popular", "Siembra", "Crecer", "Reservas"]),
        ["ARS"] = ("tblARS", ["SeNaSa", "Humano", "Palic", "Universal"]),
    };

    public static void ConfigureCatalogos(this ModelBuilder model)
    {
        foreach (var (campo, (tabla, valores)) in Datos)
        {
            model.SharedTypeEntity<EntradaCatalogo>(tabla, entity =>
            {
                entity.ToTable(tabla);
                entity.Property(item => item.Nombre).HasMaxLength(50).IsUnicode(false).IsRequired();
                entity.Property(item => item.Inactivo).HasDefaultValue(false);
                entity.HasQueryFilter(item => !item.Inactivo);
                entity.HasData(valores.Select((nombre, index) =>
                    new EntradaCatalogo { Id = index + 1, Nombre = nombre }));
            });
        }
    }

    public static async Task<Dictionary<string, string[]>> LeerAsync(RegistroContext db)
    {
        var resultados = new Dictionary<string, string[]>();
        foreach (var (campo, (tabla, _)) in Datos)
        {
            resultados[campo] = await db.Set<EntradaCatalogo>(tabla)
                .OrderBy(item => item.Nombre).Select(item => item.Nombre).ToArrayAsync();
        }

        return resultados;
    }
}
