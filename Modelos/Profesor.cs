using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroPersonas.Modelos
{
    [Table("Profesores")]
    public class Profesor : Persona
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
}
