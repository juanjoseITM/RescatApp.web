using Microsoft.AspNetCore.Mvc;
using RescatApp.Web.Filters;
using RescatApp.Web.Models;
using RescatApp.Web.Services;

namespace RescatApp.Web.Controllers
{
    [SesionRequerida]
    public class SolicitudesController : Controller
    {
        private readonly ApiService _api;

        public SolicitudesController(ApiService api)
        {
            _api = api;
        }

        // Todas las solicitudes, o solo las del usuario en sesión si mias = true
        public async Task<IActionResult> Index(bool mias = false)
        {
            var ruta = mias
                ? $"api/SolicitudesAdopcion/usuario/{HttpContext.Session.GetInt32(Sesion.IdUsuario)}"
                : "api/SolicitudesAdopcion";

            ViewBag.Mias = mias;
            await CargarListasAsync();
            var solicitudes = await _api.ObtenerAsync<List<Solicitud>>(ruta) ?? new();
            return View(solicitudes);
        }

        public async Task<IActionResult> Crear(int idMascota = 0)
        {
            await CargarListasAsync();
            var solicitud = new Solicitud
            {
                IdMascota = idMascota,
                IdAdoptante = HttpContext.Session.GetInt32(Sesion.IdUsuario) ?? 0
            };
            return View(solicitud);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Solicitud solicitud)
        {
            if (!ModelState.IsValid)
            {
                await CargarListasAsync();
                return View(solicitud);
            }

            var resultado = await _api.PostAsync("api/SolicitudesAdopcion", solicitud);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                await CargarListasAsync();
                return View(solicitud);
            }

            TempData["Exito"] = "Solicitud de adopción enviada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            // La API recibe el estado nuevo como un texto JSON en el cuerpo del PATCH
            var resultado = await _api.PatchAsync($"api/SolicitudesAdopcion/{id}/estado", estado);
            if (resultado.Exito)
            {
                TempData["Exito"] = $"Solicitud {id} ahora está {estado}.";
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }

        // Mascotas y usuarios para mostrar nombres en vez de ids y llenar los selects
        private async Task CargarListasAsync()
        {
            ViewBag.Mascotas = await _api.ObtenerAsync<List<Mascota>>("api/Mascotas") ?? new();
            ViewBag.Usuarios = await _api.ObtenerAsync<List<Usuario>>("api/Usuarios") ?? new();
        }
    }
}
