using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Data;
using PipWebApp.Models;

namespace PipWebApp.Controllers;

[Authorize]
public sealed class ExercisesController : Controller
{
    private readonly FitnessDb _db;
    public ExercisesController(FitnessDb db) { _db = db; _db.Initialize(); }
    public IActionResult Index(string? q) => View(_db.GetExercises(CurrentUserId, q));
    public IActionResult Details(int id, int? sessionId)
    {
        var exercise = _db.GetExercise(id, CurrentUserId);
        if (exercise is null) return NotFound();

        var session = sessionId.HasValue ? _db.GetWorkoutSession(sessionId.Value, CurrentUserId) : null;
        var configuredExercise = session?.Exercises.FirstOrDefault(item => item.ExerciseId == id);
        if (configuredExercise is not null)
        {
            exercise.Name = configuredExercise.Name;
            exercise.Instructions = configuredExercise.Instructions;
            exercise.Tips = configuredExercise.Tips;
            exercise.TargetSets = configuredExercise.TargetSets;
            exercise.TargetRepetitions = configuredExercise.TargetRepetitions;
            exercise.RestSeconds = configuredExercise.RestSeconds;
            exercise.DurationMinutes = configuredExercise.DurationMinutes;
        }
        return View(new ExerciseDetailsViewModel
        {
            Exercise = exercise,
            SessionId = session?.Session.Id,
            CanLogResult = session?.Session.Status == "in_progress"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ToggleFavorite(int id, string? returnUrl)
    {
        _db.ToggleFavorite(id, CurrentUserId);
        return Redirect(returnUrl is { Length: > 0 } ? returnUrl : Url.Action(nameof(Index))!);
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
