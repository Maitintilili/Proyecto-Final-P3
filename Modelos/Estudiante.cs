using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroPersonas.Modelos
{
    [Table("Estudiantes")]
    public class Estudiante : Persona, IValidatableObject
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

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Apellido))
            {
                yield return new ValidationResult("El campo Apellido es obligatorio.", new[] { nameof(Apellido) });
            }
        }
    }

}
