using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PipWebApp.Data;
using PipWebApp.Models;

namespace PipWebApp.Controllers;

[Authorize]
public sealed class ProfileController : Controller
{
    private readonly AuthDb _auth;
    private readonly FitnessDb _fitness;

    public ProfileController(AuthDb auth, FitnessDb fitness)
    {
        _auth = auth;
        _fitness = fitness;
        _auth.Initialize();
    }

    [HttpGet]
    public IActionResult Index() => View(BuildPage());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProfile([Bind(Prefix = "Account")] ProfileAccountInput input)
    {
        if (!ModelState.IsValid) return View(nameof(Index), BuildPage(input));
        if (!_auth.UpdateProfile(CurrentUserId, input.DisplayName, input.Email))
        {
            ModelState.AddModelError("Account.Email", "Пользователь с таким email уже существует.");
            return View(nameof(Index), BuildPage(input));
        }

        await RefreshCookie();
        TempData["Notice"] = "Данные профиля обновлены.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ProfilePasswordInput input)
    {
        if (!ModelState.IsValid) return View(nameof(Index), BuildPage(null, input));
        var user = _auth.FindById(CurrentUserId);
        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash) || !PasswordService.Verify(input.CurrentPassword, user.PasswordHash))
        {
            ModelState.AddModelError("Password.CurrentPassword", "Текущий пароль введён неверно.");
            return View(nameof(Index), BuildPage(null, input));
        }

        _auth.UpdatePassword(CurrentUserId, PasswordService.Hash(input.NewPassword));
        await RefreshCookie();
        TempData["Notice"] = "Пароль изменён.";
        return RedirectToAction(nameof(Index));
    }

    private ProfilePageViewModel BuildPage(ProfileAccountInput? account = null, ProfilePasswordInput? password = null)
    {
        var user = _auth.FindById(CurrentUserId)!;
        var dashboard = _fitness.GetDashboard(CurrentUserId, User.IsInRole("Admin"));
        var workouts = _fitness.GetWorkoutSessions(CurrentUserId);
        return new ProfilePageViewModel
        {
            Account = account ?? new ProfileAccountInput { DisplayName = user.DisplayName, Email = user.Email },
            Password = password ?? new ProfilePasswordInput(),
            PlanCount = dashboard.PlanCount,
            FavoriteCount = dashboard.FavoriteCount,
            TotalWorkoutCount = workouts.Count,
            CompletedWorkoutCount = workouts.Count(item => item.Status == "completed"),
            Roles = user.Roles
        };
    }

    private async Task RefreshCookie()
    {
        var user = _auth.FindById(CurrentUserId)!;
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.DisplayName),
            new(ClaimTypes.Email, user.Email)
        };
        claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { IsPersistent = true });
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
