using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Data;

namespace PipWebApp.Controllers;

[Authorize]
public sealed class WorkoutController : Controller
{
    private readonly FitnessDb _db;

    public WorkoutController(FitnessDb db)
    {
        _db = db;
        _db.Initialize();
    }

    public IActionResult Index() => View(_db.GetWorkoutSessions(CurrentUserId));

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Start(int planId)
    {
        var sessionId = _db.StartWorkout(planId, CurrentUserId, User.IsInRole("Admin"));
        if (!sessionId.HasValue)
        {
            TempData["Notice"] = "В этом плане пока нет упражнений. Открой план и добавь хотя бы одно упражнение.";
            return RedirectToAction("Index", "Plans");
        }

        return RedirectToAction(nameof(Details), new { id = sessionId.Value });
    }

    public IActionResult Details(int id)
    {
        var session = _db.GetWorkoutSession(id, CurrentUserId);
        return session is null ? NotFound() : View(session);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult UpdateExercise(int sessionId, int exerciseId, bool completed, int repetitions, string? weightKg)
    {
        var session = _db.GetWorkoutSession(sessionId, CurrentUserId);
        if (session is null) return NotFound();
        if (session.Session.Status == "completed")
        {
            TempData["Notice"] = "Завершённую тренировку нельзя изменить.";
            return RedirectToAction(nameof(Details), new { id = sessionId });
        }

        if (!TryParseWeight(weightKg, out var parsedWeight))
        {
            TempData["Notice"] = "Вес укажи числом, например 12.5 или 12,5.";
            return RedirectToAction(nameof(Details), new { id = sessionId });
        }

        _db.UpdateSessionExercise(sessionId, CurrentUserId, exerciseId, completed, repetitions, parsedWeight);
        TempData["Notice"] = "Прогресс упражнения сохранён.";
        return RedirectToAction(nameof(Details), new { id = sessionId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Complete(int id)
    {
        var session = _db.GetWorkoutSession(id, CurrentUserId);
        if (session is null) return NotFound();

        _db.CompleteWorkout(id, CurrentUserId);
        TempData["Notice"] = "Тренировка завершена. Отличная работа!";
        return RedirectToAction(nameof(Details), new { id });
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static bool TryParseWeight(string? value, out decimal? weight)
    {
        weight = null;
        if (string.IsNullOrWhiteSpace(value)) return true;
        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var invariant))
        {
            weight = invariant;
            return invariant >= 0 && invariant <= 1000;
        }
        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var current))
        {
            weight = current;
            return current >= 0 && current <= 1000;
        }
        return false;
    }
}
