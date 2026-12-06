using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BazaFilmow.Models;

namespace BazaFilmow.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Movies");

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
