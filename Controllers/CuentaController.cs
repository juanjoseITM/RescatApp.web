using Microsoft.AspNetCore.Mvc;
using RescatApp.Web.Models;
using RescatApp.Web.Services;

namespace RescatApp.Web.Controllers
{
    public class CuentaController : Controller
    {
        private readonly ApiService _api;

        public CuentaController(ApiService api)
        {
            _api = api;
        }

        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var resultado = await _api.PostAsync("api/Usuarios/login", modelo);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(modelo);
            }

            // Se guarda el token y los datos del usuario para las siguientes peticiones
            var login = resultado.Leer<LoginRespuesta>()!;
            HttpContext.Session.SetString(Sesion.Token, login.Token);
            HttpContext.Session.SetInt32(Sesion.IdUsuario, login.Usuario.IdUsuario);
            HttpContext.Session.SetString(Sesion.Nombre, login.Usuario.Nombre);
            HttpContext.Session.SetString(Sesion.Rol, login.Usuario.Rol);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Registro() => View(new Usuario());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Clave))
            {
                ModelState.AddModelError(nameof(Usuario.Clave), "La clave es obligatoria.");
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            var resultado = await _api.PostAsync("api/Usuarios", usuario);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return View(usuario);
            }

            TempData["Exito"] = "Cuenta creada. Ya puede iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        public IActionResult Salir()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
