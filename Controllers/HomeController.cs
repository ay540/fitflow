using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Models;
using PipWebApp.Data;

namespace PipWebApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly FitnessDb _db;
    public HomeController(FitnessDb db) { _db = db; _db.Initialize(); }

    public IActionResult Index()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return View(_db.GetDashboard(userId, User.IsInRole("Admin")));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
