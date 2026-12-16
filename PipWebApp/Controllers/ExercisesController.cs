using Microsoft.AspNetCore.Mvc;
using PipWebApp.Data;

namespace PipWebApp.Controllers;

public sealed class ExercisesController : Controller
{
    private readonly FitnessDb _db;
    public ExercisesController(FitnessDb db) { _db = db; _db.Initialize(); }
    public IActionResult Index(string? q) => View(_db.GetExercises(q));
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ToggleFavorite(int id, string? returnUrl)
    {
        _db.ToggleFavorite(id);
        return Redirect(returnUrl is { Length: > 0 } ? returnUrl : Url.Action(nameof(Index))!);
    }
}
