using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BarberiaApp.Data;
using BarberiaApp.Models;
using Microsoft.Extensions.Logging;

namespace BarberiaApp.Controllers
{
    public class ReservasController : Controller
    {
        private readonly BarberiaDbContext _context;
        private readonly ILogger<ReservasController> _logger;

        public ReservasController(BarberiaDbContext context, ILogger<ReservasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Reservas
        // Muestra la lista de todas las reservas, incluyendo la información de Empleado y Servicio.
        public async Task<IActionResult> Index()
        {
            // CRÍTICO: Usando _context.Reservas (plural)
            var barberiaDbContext = _context.Reservas.Include(r => r.Empleado).Include(r => r.Servicio);
            return View(await barberiaDbContext.ToListAsync());
        }

        // GET: Reservas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // CRÍTICO: Usando _context.Reservas (plural)
            var reserva = await _context.Reservas
                .Include(r => r.Empleado)
                .Include(r => r.Servicio)
                .FirstOrDefaultAsync(m => m.ReservaID == id);

            if (reserva == null)
            {
                return NotFound();
            }

            return View(reserva);
        }

        // GET: Reservas/Create
        // Muestra el formulario de creación. Carga las listas de Empleados y Servicios.
        public IActionResult Create()
        {
            // MEJORA: Carga la lista de empleados usando Nombre y Apellido para mejor visualización
            ViewData["EmpleadoID"] = new SelectList(
                _context.Empleados.Select(e => new
                {
                    e.EmpleadoID,
                    NombreCompleto = e.Nombre + " " + e.Apellido
                }),
                "EmpleadoID",
                "NombreCompleto");

            ViewData["ServicioID"] = new SelectList(_context.Servicios, "ServicioID", "NombreServicio");

            return View();
        }

        // POST: Reservas/Create
        // Procesa el envío del formulario.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReservaID,EmpleadoID,ServicioID,FechaHoraCita,NombreCliente,TelefonoCliente")] Reserva reserva)
        {
            // Aquí es donde falla si la FechaHoraCita no tiene el formato esperado.
            if (ModelState.IsValid)
            {
                _context.Add(reserva);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // --- Depuración: registrar y mostrar por qué ModelState no es válido ---
            var errors = ModelState
                .Where(kvp => kvp.Value.Errors.Count > 0)
                .Select(kvp => $"{kvp.Key}: {string.Join(", ", kvp.Value.Errors.Select(e => e.ErrorMessage))}")
                .ToList();

            string errorSummary;
            if (errors.Any())
            {
                errorSummary = string.Join(" | ", errors);
            }
            else
            {
                // Si no hay errores de ModelState, mostramos los valores recibidos para detectar binding vacío
                errorSummary = $"Valores recibidos -> EmpleadoID={reserva?.EmpleadoID}, ServicioID={reserva?.ServicioID}, FechaHoraCita={reserva?.FechaHoraCita:o}, NombreCliente='{reserva?.NombreCliente}', TelefonoCliente='{reserva?.TelefonoCliente}'";
            }

            _logger.LogWarning("Create Reserva falló validación: {ErrorSummary}", errorSummary);
            // Añadimos un error de modelo para que aparezca en la validación summary en la vista
            ModelState.AddModelError(string.Empty, "DEBUG: " + errorSummary);
            // -----------------------------------------------------------------

            // Si la validación falla (ej. fecha incorrecta o campo vacío), recarga las listas
            // para que el usuario pueda intentar de nuevo, y retorna la vista con los errores.
            ViewData["EmpleadoID"] = new SelectList(
                _context.Empleados.Select(e => new
                {
                    e.EmpleadoID,
                    NombreCompleto = e.Nombre + " " + e.Apellido
                }),
                "EmpleadoID",
                "NombreCompleto",
                reserva.EmpleadoID);

            ViewData["ServicioID"] = new SelectList(_context.Servicios, "ServicioID", "NombreServicio", reserva.ServicioID);

            // Retorna la vista con el objeto 'reserva' que contiene los errores de validación
            return View(reserva);
        }

        // GET: Reservas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // CRÍTICO: Usando _context.Reservas (plural)
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null)
            {
                return NotFound();
            }

            ViewData["EmpleadoID"] = new SelectList(
                _context.Empleados.Select(e => new
                {
                    e.EmpleadoID,
                    NombreCompleto = e.Nombre + " " + e.Apellido
                }),
                "EmpleadoID",
                "NombreCompleto",
                reserva.EmpleadoID);

            ViewData["ServicioID"] = new SelectList(_context.Servicios, "ServicioID", "NombreServicio", reserva.ServicioID);

            return View(reserva);
        }

        // POST: Reservas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReservaID,EmpleadoID,ServicioID,FechaHoraCita,NombreCliente,TelefonoCliente")] Reserva reserva)
        {
            if (id != reserva.ReservaID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reserva);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservaExists(reserva.ReservaID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmpleadoID"] = new SelectList(
                _context.Empleados.Select(e => new
                {
                    e.EmpleadoID,
                    NombreCompleto = e.Nombre + " " + e.Apellido
                }),
                "EmpleadoID",
                "NombreCompleto",
                reserva.EmpleadoID);

            ViewData["ServicioID"] = new SelectList(_context.Servicios, "ServicioID", "NombreServicio", reserva.ServicioID);

            return View(reserva);
        }

        // GET: Reservas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // CRÍTICO: Usando _context.Reservas (plural)
            var reserva = await _context.Reservas
                .Include(r => r.Empleado)
                .Include(r => r.Servicio)
                .FirstOrDefaultAsync(m => m.ReservaID == id);
            if (reserva == null)
            {
                return NotFound();
            }

            return View(reserva);
        }

        // POST: Reservas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // CRÍTICO: Usando _context.Reservas (plural)
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva != null)
            {
                _context.Reservas.Remove(reserva);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservaExists(int id)
        {
            // CRÍTICO: Usando _context.Reservas (plural)
            return _context.Reservas.Any(e => e.ReservaID == id);
        }
    }
}