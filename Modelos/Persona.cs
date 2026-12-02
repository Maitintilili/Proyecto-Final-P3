using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroPersonas.Modelos;

public abstract class Persona
{
    public int Id { get; set; }
    public bool Inactivo { get; set; }

    [Display(Name = "Departamento")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? Departamento { get; set; }

    [Display(Name = "AFP")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? AFP { get; set; }

    [Display(Name = "ARS")]
    [StringLength(50, ErrorMessage = "El campo {0} admite hasta {1} caracteres.")]
    public string? ARS { get; set; }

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