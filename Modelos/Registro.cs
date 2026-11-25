using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RegistroPersonas.Modelos;

public abstract class Registro
{
    public int Id { get; set; }
    public bool Inactivo { get; set; }

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(40, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string Nombre { get; set; } = "";

    [Display(Name = "Apellido")]
    [StringLength(40, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Apellido { get; set; }

    [Display(Name = "Cédula")]
    [StringLength(13, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Cedula { get; set; }

    [Display(Name = "Fecha de nacimiento")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public DateOnly? FechaNacimiento { get; set; }

    [Display(Name = "Fecha de ingreso")]
    public DateOnly? FechaIngreso { get; set; }

    [Display(Name = "Sexo")]
    [StringLength(10, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Sexo { get; set; }

    [Display(Name = "Estado civil")]
    [StringLength(15, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? EstadoCivil { get; set; }

    [Display(Name = "Tipo de sangre")]
    [StringLength(3, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? TipoSangre { get; set; }

    [Display(Name = "Nacionalidad")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Nacionalidad { get; set; }

    [Display(Name = "Religión")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Religion { get; set; }

    [Display(Name = "Teléfono")]
    [StringLength(25, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Telefono { get; set; }

    [Display(Name = "Correo electrónico")]
    [StringLength(120, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    [EmailAddress(ErrorMessage = "Introduce un correo electrónico válido.")]
    public string? Email { get; set; }

    [Display(Name = "Dirección")]
    [StringLength(100, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Direccion { get; set; }

    [Display(Name = "Observaciones")]
    [StringLength(1000, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Observaciones { get; set; }
}

public sealed class Estudiante : Registro
{
    [Display(Name = "Matrícula")]
    [StringLength(20, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Matricula { get; set; }

    [Display(Name = "Ocupación")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Ocupacion { get; set; }

    [Display(Name = "Nombre del padre")]
    [StringLength(60, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? NombrePadre { get; set; }

    [Display(Name = "Nombre de la madre")]
    [StringLength(60, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? NombreMadre { get; set; }

    [Display(Name = "Tipo de colegio")]
    [StringLength(10, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? TipoColegio { get; set; }

    [Display(Name = "Carrera")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Carrera { get; set; }
}

public sealed class Profesor : Registro
{
    [Display(Name = "Código")]
    [StringLength(20, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Codigo { get; set; }

    [Display(Name = "Ocupación")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Ocupacion { get; set; }

    [Display(Name = "Título de la carrera de grado")]
    [StringLength(100, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? TituloGrado { get; set; }

    [Display(Name = "Mayor grado académico alcanzado")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? GradoAcademico { get; set; }

    [Display(Name = "Categoría profesoral")]
    [StringLength(20, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? CategoriaProfesoral { get; set; }

    [Display(Name = "Facultad")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Facultad { get; set; }
}

public sealed class Empleado : Registro
{
    [Display(Name = "Código")]
    [StringLength(20, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Codigo { get; set; }

    [Display(Name = "Salario mensual")]
    [Precision(18, 2)]
    [Range(typeof(decimal), "0", "9999999999999999", ErrorMessage = "Introduce un salario válido.")]
    public decimal? SalarioMensual { get; set; }

    [Display(Name = "Departamento")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Departamento { get; set; }

    [Display(Name = "Nombre del contacto de emergencia")]
    [StringLength(60, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? NombreContactoEmergencia { get; set; }

    [Display(Name = "Teléfono del contacto de emergencia")]
    [StringLength(25, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? TelefonoContactoEmergencia { get; set; }

    [Display(Name = "AFP")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? AFP { get; set; }

    [Display(Name = "ARS")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? ARS { get; set; }
}
