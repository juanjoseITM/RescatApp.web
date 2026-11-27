using Microsoft.AspNetCore.Mvc;
using RescatApp.Web.Filters;
using RescatApp.Web.Models;
using RescatApp.Web.Services;

namespace RescatApp.Web.Controllers
{
    [SesionRequerida]
    public class SeguimientosController : Controller
    {
        private readonly ApiService _api;

        public SeguimientosController(ApiService api)
        {
            _api = api;
        }

        // Seguimientos post-adopción de una mascota, con el formulario para agregar uno nuevo
        public async Task<IActionResult> Index(int idMascota)
        {
            var mascota = await _api.ObtenerAsync<Mascota>($"api/Mascotas/{idMascota}");
            if (mascota == null)
            {
                return NotFound();
            }

            ViewBag.Mascota = mascota;
            ViewBag.Usuarios = await _api.ObtenerAsync<List<Usuario>>("api/Usuarios") ?? new();
            var seguimientos = await _api.ObtenerAsync<List<Seguimiento>>($"api/Seguimientos/mascota/{idMascota}") ?? new();
            return View(seguimientos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Seguimiento seguimiento)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Index), new { idMascota = seguimiento.IdMascota });
            }

            var resultado = await _api.PostAsync("api/Seguimientos", seguimiento);
            if (resultado.Exito)
            {
                TempData["Exito"] = "Seguimiento registrado.";
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index), new { idMascota = seguimiento.IdMascota });
        }
    }
}
