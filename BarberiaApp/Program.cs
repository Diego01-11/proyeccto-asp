// ----------------------------------------------------------------------------------
// USINGS - DEBEN IR PRIMERO
// ----------------------------------------------------------------------------------
using BarberiaApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------------------------------
// CORRECCIÓN 1: AGREGAR SOPORTE PARA CONTROLADORES Y VISTAS (MVC)
// ----------------------------------------------------------------------------------

// Servicios para Controladores y Vistas (necesario para ServiciosController)
builder.Services.AddControllersWithViews();

// ----------------------------------------------------------------------------------
// REGISTRO DEL CONTEXTO DE BASE DE DATOS
// ----------------------------------------------------------------------------------

// Obtener la cadena de conexión "DefaultConnection" del archivo appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registrar el DbContext (BarberiaDbContext).
builder.Services.AddDbContext<BarberiaDbContext>(options =>
    options.UseSqlServer(connectionString));

// Servicios para Razor Pages (si las necesitas, si no, puedes quitarlas)
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Página de excepción detallada en desarrollo
    app.UseDeveloperExceptionPage();
}
else
{
    // Manejo de errores en producción
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. Cambiar si procede.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ----------------------------------------------------------------------------------
// CORRECCIÓN 2: MAPEAR LA RUTA PREDETERMINADA DEL CONTROLADOR
// ----------------------------------------------------------------------------------

// 1. Mapea la ruta de los controladores MVC (ESTO RESUELVE EL 404 PARA /Servicios)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 2. Mapea Razor Pages (Si tienes páginas en /Pages)
app.MapRazorPages();

app.Run();
