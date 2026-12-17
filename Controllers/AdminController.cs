using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Data;
using PipWebApp.Models;

namespace PipWebApp.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController : Controller
{
    private readonly AuthDb _auth;

    public AdminController(AuthDb auth)
    {
        _auth = auth;
        _auth.Initialize();
    }

    public IActionResult Index() => View(new AdminUsersViewModel { Users = _auth.GetUsers() });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult SetActive(int id, bool isActive)
    {
        _auth.SetActive(id, isActive);
        TempData["Notice"] = isActive ? "Пользователь активирован." : "Пользователь заблокирован.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult SetRole(int id, string role, bool enabled)
    {
        _auth.SetRole(id, role, enabled);
        TempData["Notice"] = "Роли пользователя обновлены.";
        return RedirectToAction(nameof(Index));
    }
}
