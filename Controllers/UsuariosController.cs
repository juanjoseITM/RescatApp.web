using Microsoft.AspNetCore.Mvc;
using RescatApp.Web.Filters;
using RescatApp.Web.Models;
using RescatApp.Web.Services;

namespace RescatApp.Web.Controllers
{
    [SesionRequerida]
    public class UsuariosController : Controller
    {
        private readonly ApiService _api;

        public UsuariosController(ApiService api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _api.ObtenerAsync<List<Usuario>>("api/Usuarios") ?? new();
            return View(usuarios);
        }

        public IActionResult Crear() => View("Formulario", new Usuario());

        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await _api.ObtenerAsync<Usuario>($"api/Usuarios/{id}");
            return usuario == null ? NotFound() : View("Formulario", usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(Usuario usuario)
        {
            bool esNuevo = usuario.IdUsuario == 0;
            if (esNuevo && string.IsNullOrWhiteSpace(usuario.Clave))
            {
                ModelState.AddModelError(nameof(Usuario.Clave), "La clave es obligatoria.");
            }

            if (!ModelState.IsValid)
            {
                return View("Formulario", usuario);
            }

            var resultado = esNuevo
                ? await _api.PostAsync("api/Usuarios", usuario)
                : await _api.PutAsync($"api/Usuarios/{usuario.IdUsuario}", usuario);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View("Formulario", usuario);
            }

            TempData["Exito"] = esNuevo ? "Usuario creado." : "Usuario actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _api.DeleteAsync($"api/Usuarios/{id}");
            if (resultado.Exito)
            {
                TempData["Exito"] = "Usuario eliminado.";
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
