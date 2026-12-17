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
