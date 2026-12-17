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
    public IActionResult Create() => View(PreparePlan(new WorkoutPlan()));
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(WorkoutPlan plan)
    {
        if (!ModelState.IsValid) return View(PreparePlan(plan));
        var planId = _db.SavePlan(plan, CurrentUserId, User.IsInRole("Admin"));
        _db.SetPlanExercises(planId, plan.ExerciseItems);
        TempData["Notice"] = "План добавлен в библиотеку.";
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Edit(int id)
    {
        var plan = _db.GetPlan(id, CurrentUserId, User.IsInRole("Admin"));
        if (plan is null) return NotFound();
        if (!plan.CanEdit)
        {
            TempData["Notice"] = "Это общий шаблон. Сначала скопируй его в свои планы.";
            return RedirectToAction(nameof(Index));
        }
        return View(PreparePlan(plan));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, WorkoutPlan plan)
    {
        if (id != plan.Id) return BadRequest();
        var existing = _db.GetPlan(id, CurrentUserId, User.IsInRole("Admin"));
        if (existing is null) return NotFound();
        if (!existing.CanEdit)
        {
            TempData["Notice"] = "Общий шаблон нельзя изменить. Скопируй его в свои планы.";
            return RedirectToAction(nameof(Index));
        }
        if (!ModelState.IsValid) return View(PreparePlan(plan));
        _db.SavePlan(plan, CurrentUserId, User.IsInRole("Admin"));
        _db.SetPlanExercises(plan.Id, plan.ExerciseItems);
        TempData["Notice"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var plan = _db.GetPlan(id, CurrentUserId, User.IsInRole("Admin"));
        if (plan is null) return NotFound();
        if (!plan.CanEdit)
        {
            TempData["Notice"] = "Общий шаблон нельзя удалить.";
            return RedirectToAction(nameof(Index));
        }
        _db.DeletePlan(id, CurrentUserId, User.IsInRole("Admin")); TempData["Notice"] = "План удалён.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Clone(int id)
    {
        var source = _db.GetPlan(id, CurrentUserId, User.IsInRole("Admin"));
        if (source is null) return NotFound();

        var copy = new WorkoutPlan
        {
            Name = $"{source.Name} — моя копия",
            Goal = source.Goal,
            Level = source.Level,
            DurationWeeks = source.DurationWeeks,
            Description = source.Description
        };
        var newId = _db.SavePlan(copy, CurrentUserId);
        _db.SetPlanExercises(newId, _db.GetPlanExerciseItems(source.Id));
        TempData["Notice"] = "Шаблон скопирован. Теперь его можно изменять и выполнять.";
        return RedirectToAction(nameof(Edit), new { id = newId });
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private WorkoutPlan PreparePlan(WorkoutPlan plan)
    {
        if (plan.ExerciseItems.Count == 0) plan.ExerciseItems = _db.GetPlanExerciseItems(plan.Id).ToList();
        plan.AvailableExercises = _db.GetExercises(CurrentUserId);
        return plan;
    }
}
