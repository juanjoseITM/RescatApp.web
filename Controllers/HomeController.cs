using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RescatApp.Web.Filters;
using RescatApp.Web.Models;

namespace RescatApp.Web.Controllers;

public class HomeController : Controller
{
    [SesionRequerida]
    public IActionResult Index()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
