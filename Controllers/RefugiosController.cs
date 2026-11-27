using Microsoft.AspNetCore.Mvc;
using RescatApp.Web.Filters;
using RescatApp.Web.Models;
using RescatApp.Web.Services;

namespace RescatApp.Web.Controllers
{
    [SesionRequerida]
    public class RefugiosController : Controller
    {
        private readonly ApiService _api;

        public RefugiosController(ApiService api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var refugios = await _api.ObtenerAsync<List<Refugio>>("api/Refugios") ?? new();
            return View(refugios);
        }

        public IActionResult Crear() => View(new Refugio());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Refugio refugio)
        {
            if (!ModelState.IsValid)
            {
                return View(refugio);
            }

            var resultado = await _api.PostAsync("api/Refugios", refugio);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(refugio);
            }

            TempData["Exito"] = "Refugio registrado.";
            return RedirectToAction(nameof(Index));
        }
    }
}
