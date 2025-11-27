using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BarberiaApp.Models;

namespace BarberiaApp.Data
{
    public class BarberiaDbContext : DbContext
    {
        public BarberiaDbContext(DbContextOptions<BarberiaDbContext> options)
            : base(options)
        {
        }

        public DbSet<BarberiaApp.Models.Servicio> Servicios { get; set; } = default!;
        public DbSet<BarberiaApp.Models.Empleado> Empleados { get; set; } = default!;

        // CORRECCIÓN: DEBE SER "Reservas" (plural)
        public DbSet<BarberiaApp.Models.Reserva> Reservas { get; set; } = default!;

    }
}
