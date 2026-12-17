using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Data;

namespace PipWebApp.Controllers;

[Authorize]
public sealed class ExercisesController : Controller
{
    private readonly FitnessDb _db;
    public ExercisesController(FitnessDb db) { _db = db; _db.Initialize(); }
    public IActionResult Index(string? q) => View(_db.GetExercises(CurrentUserId, q));
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ToggleFavorite(int id, string? returnUrl)
    {
        _db.ToggleFavorite(id, CurrentUserId);
        return Redirect(returnUrl is { Length: > 0 } ? returnUrl : Url.Action(nameof(Index))!);
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
