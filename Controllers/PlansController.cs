using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Data;
using PipWebApp.Models;

namespace PipWebApp.Controllers;

[Authorize]
public sealed class PlansController : Controller
{
    private readonly FitnessDb _db;
    public PlansController(FitnessDb db) { _db = db; _db.Initialize(); }
    public IActionResult Index(string? q) => View(_db.GetPlans(q, CurrentUserId, User.IsInRole("Admin")));
    public IActionResult Create() => View(new WorkoutPlan());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(WorkoutPlan plan)
    {
        if (!ModelState.IsValid) return View(plan);
        _db.SavePlan(plan, CurrentUserId, User.IsInRole("Admin")); TempData["Notice"] = "План добавлен в библиотеку.";
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Edit(int id)
    {
        var plan = _db.GetPlan(id, CurrentUserId, User.IsInRole("Admin")); return plan is null ? NotFound() : View(plan);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, WorkoutPlan plan)
    {
        if (id != plan.Id) return BadRequest();
        if (!ModelState.IsValid) return View(plan);
        _db.SavePlan(plan, CurrentUserId, User.IsInRole("Admin")); TempData["Notice"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _db.DeletePlan(id, CurrentUserId, User.IsInRole("Admin")); TempData["Notice"] = "План удалён.";
        return RedirectToAction(nameof(Index));
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
