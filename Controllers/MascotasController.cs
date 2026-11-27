using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using RescatApp.Web.Filters;
using RescatApp.Web.Models;
using RescatApp.Web.Services;

namespace RescatApp.Web.Controllers
{
    [SesionRequerida]
    public class MascotasController : Controller
    {
        private readonly ApiService _api;

        public MascotasController(ApiService api)
        {
            _api = api;
        }

        // Lista con filtros opcionales por especie y tamaño (la API los recibe por query string)
        public async Task<IActionResult> Index(string? especie, string? tamano)
        {
            var ruta = QueryHelpers.AddQueryString("api/Mascotas", new Dictionary<string, string?>
            {
                ["especie"] = especie,
                ["tamano"] = tamano
            });

            ViewBag.Especie = especie;
            ViewBag.Tamano = tamano;
            var mascotas = await _api.ObtenerAsync<List<Mascota>>(ruta) ?? new();
            return View(mascotas);
        }

        public async Task<IActionResult> Crear()
        {
            await CargarUsuariosAsync();
            return View("Formulario", new Mascota());
        }

        public async Task<IActionResult> Editar(int id)
        {
            var mascota = await _api.ObtenerAsync<Mascota>($"api/Mascotas/{id}");
            if (mascota == null)
            {
                return NotFound();
            }

            await CargarUsuariosAsync();
            return View("Formulario", mascota);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(Mascota mascota)
        {
            bool esNueva = mascota.IdMascota == 0;
            if (!ModelState.IsValid)
            {
                await CargarUsuariosAsync();
                return View("Formulario", mascota);
            }

            var resultado = esNueva
                ? await _api.PostAsync("api/Mascotas", mascota)
                : await _api.PutAsync($"api/Mascotas/{mascota.IdMascota}", mascota);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                await CargarUsuariosAsync();
                return View("Formulario", mascota);
            }

            TempData["Exito"] = esNueva ? "Mascota registrada." : "Mascota actualizada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _api.DeleteAsync($"api/Mascotas/{id}");
            if (resultado.Exito)
            {
                TempData["Exito"] = "Mascota eliminada.";
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }

        // Lista de usuarios para escoger el rescatista en el formulario
        private async Task CargarUsuariosAsync()
        {
            ViewBag.Usuarios = await _api.ObtenerAsync<List<Usuario>>("api/Usuarios") ?? new();
        }
    }
}
