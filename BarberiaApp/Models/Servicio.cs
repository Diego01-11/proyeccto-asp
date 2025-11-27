using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BarberiaApp.Models
{
    // Define el nombre de la tabla en SQL Server
    [Table("Servicios")]
    public class Servicio
    {
        [Key]
        public int ServicioID { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreServicio { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Precio { get; set; }

        public int DuracionMinutos { get; set; }
    }
}