using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RescatApp.Web.Services;

namespace RescatApp.Web.Filters
{
    // Si no hay sesión iniciada, manda al login antes de ejecutar la acción
    public class SesionRequeridaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(context.HttpContext.Session.GetString(Sesion.Token)))
            {
                context.Result = new RedirectToActionResult("Login", "Cuenta", null);
            }
        }
    }
}
