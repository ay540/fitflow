using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Data;
using PipWebApp.Models;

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

    [HttpGet]
    public IActionResult Calendar(DateTime? weekStart)
    {
        var requested = (weekStart ?? DateTime.Today).Date;
        var offset = ((int)requested.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        var monday = requested.AddDays(-offset);
        var sessions = _db.GetWorkoutSessions(CurrentUserId);
        var days = Enumerable.Range(0, 7).Select(dayOffset =>
        {
            var date = monday.AddDays(dayOffset);
            return new WorkoutCalendarDay
            {
                Date = date,
                Sessions = sessions.Where(session => (session.ScheduledFor ?? session.StartedAt).Date == date).ToArray()
            };
        }).ToArray();

        return View(new WorkoutCalendarViewModel
        {
            WeekStart = monday,
            Days = days,
            Plans = _db.GetPlans(null, CurrentUserId, User.IsInRole("Admin"))
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Schedule(int planId, string? scheduledFor)
    {
        if (!TryParseDateTime(scheduledFor, out var date) || date < DateTime.Now.AddMinutes(-1))
        {
            TempData["Notice"] = "Выбери корректную дату и время в будущем.";
            return RedirectToAction(nameof(Calendar));
        }
        date = DateTime.SpecifyKind(date, DateTimeKind.Unspecified);

        var sessionId = _db.ScheduleWorkout(planId, CurrentUserId, date, User.IsInRole("Admin"));
        if (!sessionId.HasValue)
        {
            TempData["Notice"] = "В этом плане пока нет упражнений. Сначала добавь блоки упражнений.";
            return RedirectToAction("Index", "Plans");
        }

        TempData["Notice"] = "Тренировка добавлена в календарь.";
        return RedirectToAction(nameof(Calendar), new { weekStart = date.Date });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Begin(int id)
    {
        var session = _db.GetWorkoutSession(id, CurrentUserId);
        if (session is null) return NotFound();
        if (session.Session.Status == "planned") _db.BeginWorkout(id, CurrentUserId);
        return RedirectToAction(nameof(Details), new { id });
    }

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
    public IActionResult UpdateExercise(int sessionId, int exerciseId, bool completed, int repetitions, string? weightKg, int step = 0)
    {
        var session = _db.GetWorkoutSession(sessionId, CurrentUserId);
        if (session is null) return NotFound();
        if (session.Session.Status == "completed")
        {
            TempData["Notice"] = "Завершённую тренировку нельзя изменить.";
            return RedirectToAction(nameof(Details), new { id = sessionId, step });
        }

        if (!TryParseWeight(weightKg, out var parsedWeight))
        {
            TempData["Notice"] = "Вес укажи числом, например 12.5 или 12,5.";
            return RedirectToAction(nameof(Details), new { id = sessionId, step });
        }

        _db.UpdateSessionExercise(sessionId, CurrentUserId, exerciseId, completed, repetitions, parsedWeight);
        TempData["Notice"] = "Прогресс упражнения сохранён.";
        return RedirectToAction(nameof(Details), new { id = sessionId, step });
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

    private static bool TryParseDateTime(string? value, out DateTime result)
    {
        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out result)
            || DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, out result);
    }
}
