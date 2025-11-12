using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaAngular_Net.Model
{
    [Table("Tarea", Schema = "dbo")]
    public class Tarea
    {
        [Key]
        public int IdTarea { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
        public string Titulo { get; set; } = null!;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [RegularExpression("Pendiente|Completada",
        ErrorMessage = "Estado debe ser 'Pendiente' o 'Completada'.")]
        public string Estado { get; set; } = null!;



        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
