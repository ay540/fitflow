using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Models;
using PipWebApp.Data;

namespace PipWebApp.Controllers;

public class HomeController : Controller
{
    private readonly FitnessDb _db;
    public HomeController(FitnessDb db) { _db = db; _db.Initialize(); }

    public IActionResult Index()
    {
        return View(_db.GetDashboard());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
