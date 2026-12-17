using System.ComponentModel.DataAnnotations;

namespace PipWebApp.Models;

public sealed class AuthUser
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; }
    public string[] Roles { get; set; } = [];
}

public sealed class LoginViewModel
{
    [Required, EmailAddress, StringLength(160)] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public sealed class RegisterViewModel
{
    [Required, StringLength(80, MinimumLength = 2)] public string DisplayName { get; set; } = "";
    [Required, EmailAddress, StringLength(160)] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password), StringLength(80, MinimumLength = 8)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = "";
}

public sealed class AdminUserRow
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string[] Roles { get; set; } = [];
}

public sealed class AdminUsersViewModel
{
    public IReadOnlyList<AdminUserRow> Users { get; set; } = [];
}

public sealed class ProfileAccountInput
{
    [Required, StringLength(80, MinimumLength = 2)] public string DisplayName { get; set; } = "";
    [Required, EmailAddress, StringLength(160)] public string Email { get; set; } = "";
}

public sealed class ProfilePasswordInput
{
    [Required, DataType(DataType.Password)] public string CurrentPassword { get; set; } = "";
    [Required, DataType(DataType.Password), StringLength(80, MinimumLength = 8)] public string NewPassword { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(NewPassword))] public string ConfirmPassword { get; set; } = "";
}

public sealed class ProfilePageViewModel
{
    public ProfileAccountInput Account { get; set; } = new();
    public ProfilePasswordInput Password { get; set; } = new();
    public int PlanCount { get; set; }
    public int FavoriteCount { get; set; }
    public int TotalWorkoutCount { get; set; }
    public int CompletedWorkoutCount { get; set; }
    public string[] Roles { get; set; } = [];
}
