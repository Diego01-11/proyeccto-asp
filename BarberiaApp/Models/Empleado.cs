using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarberiaApp.Models
{
    public class Empleado
    {
        // Llave primaria
        [Key]
        public int EmpleadoID { get; set; }

        // Nombre del empleado (requerido)
        [Required(ErrorMessage = "El nombre del empleado es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; }

         
        [Required(ErrorMessage = "El apellido del empleado es obligatorio.")]
        [StringLength(100)]
        public string Apellido { get; set; }

        [StringLength(50)]
        public string Puesto { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Display(Name = "Salario por hora")]
        public decimal SalarioPorHora { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Contratación")]
        public DateTime FechaContratacion { get; set; }
    }
}
