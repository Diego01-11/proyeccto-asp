using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BarberiaApp.Models
{
    public class Reserva
    {
        [Key]
        public int ReservaID { get; set; }

        [Display(Name = "Barbero")]
        public int EmpleadoID { get; set; }

        [Display(Name = "Servicio")]
        public int ServicioID { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y Hora de la Cita")]
        public DateTime FechaHoraCita { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [StringLength(100)]
        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; } = default!;

        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Teléfono del Cliente")]
        public string TelefonoCliente { get; set; } = default!;

        // Hacer las propiedades de navegación NULLABLE y evitar su validación
        // para que el model binder no marque errores "The Empleado field is required."
        [ValidateNever]
        public Empleado? Empleado { get; set; }

        [ValidateNever]
        public Servicio? Servicio { get; set; }
    }
}