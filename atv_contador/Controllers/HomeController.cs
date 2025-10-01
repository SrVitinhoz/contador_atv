using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using atv_contador.Models;

namespace atv_contador.Controllers;

public class HomeController : Controller
{
    // mantem a contagem na memoria da aplicacao
    private static int _contadorDeCliques = 0;

    // GET: /Home/Index
    public IActionResult Index()
    {
        var model = new ContadorModel
        {
            Cliques = _contadorDeCliques
        };

        return View(model);
    }

    // POST: /Home/Contar
    [HttpPost]
    public IActionResult Contar()
    {
        _contadorDeCliques++;
        return RedirectToAction("Index");
    }
}