using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroPersonas.Modelos
{
    [Table("Empleados")]
    public class Empleado : Persona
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
}
