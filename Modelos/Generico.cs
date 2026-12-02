using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroPersonas.Modelos
{
    public class Generico
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        [Required]
        public string Nombre { get; set; } = "";

        public bool Inactivo { get; set; }
    }
}
