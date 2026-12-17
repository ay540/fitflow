using System.Data.Common;
using PipWebApp.Models;

namespace PipWebApp.Data;

public sealed class AuthDb
{
    private readonly Database _database;
    private readonly FitnessDb _fitnessDb;
    private readonly IConfiguration _configuration;

    public AuthDb(Database database, FitnessDb fitnessDb, IConfiguration configuration)
    {
        _database = database;
        _fitnessDb = fitnessDb;
        _configuration = configuration;
    }

    public void Initialize()
    {
        _fitnessDb.Initialize();
        var email = _configuration["Authentication:AdminEmail"] ?? Environment.GetEnvironmentVariable("FITFLOW_ADMIN_EMAIL");
        var password = _configuration["Authentication:AdminPassword"] ?? Environment.GetEnvironmentVariable("FITFLOW_ADMIN_PASSWORD");
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            EnsureAdmin(email.Trim(), password);
        }
    }

    public AuthUser? FindByEmail(string email)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id,DisplayName,Email,PasswordHash,IsActive FROM Users WHERE lower(Email)=lower(@email)";
        Add(command, "@email", email.Trim());
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        var user = new AuthUser
        {
            Id = reader.GetInt32(0), DisplayName = reader.GetString(1), Email = reader.GetString(2),
            PasswordHash = reader.GetString(3), IsActive = Convert.ToBoolean(reader.GetValue(4))
        };
        reader.Close();
        user.Roles = GetRoles(connection, user.Id);
        return user;
    }

    public AuthUser? FindById(int id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id,DisplayName,Email,PasswordHash,IsActive FROM Users WHERE Id=@id";
        Add(command, "@id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        var user = new AuthUser
        {
            Id = reader.GetInt32(0), DisplayName = reader.GetString(1), Email = reader.GetString(2),
            PasswordHash = reader.GetString(3), IsActive = Convert.ToBoolean(reader.GetValue(4))
        };
        reader.Close();
        user.Roles = GetRoles(connection, user.Id);
        return user;
    }

    public int? CreateUser(string displayName, string email, string passwordHash)
    {
        using var connection = _database.OpenConnection();
        if (FindIdByEmail(connection, email) is not null) return null;
        using var transaction = connection.BeginTransaction();
        try
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = _database.IsPostgres
                ? "INSERT INTO Users(DisplayName,Email,PasswordHash,IsActive) VALUES(@displayName,@email,@passwordHash,TRUE) RETURNING Id"
                : "INSERT INTO Users(DisplayName,Email,PasswordHash,IsActive) VALUES(@displayName,@email,@passwordHash,1); SELECT last_insert_rowid()";
            Add(command, "@displayName", displayName.Trim());
            Add(command, "@email", email.Trim().ToLowerInvariant());
            Add(command, "@passwordHash", passwordHash);
            var userId = Convert.ToInt32(command.ExecuteScalar());
            using var role = connection.CreateCommand();
            role.Transaction = transaction;
            role.CommandText = _database.IsPostgres
                ? "INSERT INTO UserRoles(UserId,RoleId) SELECT @userId,Id FROM Roles WHERE Name='User' ON CONFLICT DO NOTHING"
                : "INSERT OR IGNORE INTO UserRoles(UserId,RoleId) SELECT @userId,Id FROM Roles WHERE Name='User'";
            Add(role, "@userId", userId);
            role.ExecuteNonQuery();
            transaction.Commit();
            return userId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IReadOnlyList<AdminUserRow> GetUsers()
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id,DisplayName,Email,IsActive,CreatedAt FROM Users ORDER BY Id";
        using var reader = command.ExecuteReader();
        var users = new List<AdminUserRow>();
        while (reader.Read())
        {
            users.Add(new AdminUserRow
            {
                Id = reader.GetInt32(0), DisplayName = reader.GetString(1), Email = reader.GetString(2),
                IsActive = Convert.ToBoolean(reader.GetValue(3)), CreatedAt = Convert.ToDateTime(reader.GetValue(4))
            });
        }
        reader.Close();
        foreach (var user in users) user.Roles = GetRoles(connection, user.Id);
        return users;
    }

    public void SetActive(int id, bool isActive)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Users SET IsActive=@isActive WHERE Id=@id";
        Add(command, "@isActive", isActive);
        Add(command, "@id", id);
        command.ExecuteNonQuery();
    }

    public void SetRole(int userId, string roleName, bool enabled)
    {
        if (roleName is not ("User" or "Admin")) throw new ArgumentException("Unknown role.", nameof(roleName));
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = enabled
            ? (_database.IsPostgres ? "INSERT INTO UserRoles(UserId,RoleId) SELECT @userId,Id FROM Roles WHERE Name=@role ON CONFLICT DO NOTHING" : "INSERT OR IGNORE INTO UserRoles(UserId,RoleId) SELECT @userId,Id FROM Roles WHERE Name=@role")
            : "DELETE FROM UserRoles WHERE UserId=@userId AND RoleId=(SELECT Id FROM Roles WHERE Name=@role)";
        Add(command, "@userId", userId);
        Add(command, "@role", roleName);
        command.ExecuteNonQuery();
    }

    public bool UpdateProfile(int userId, string displayName, string email)
    {
        using var connection = _database.OpenConnection();
        using var duplicate = connection.CreateCommand();
        duplicate.CommandText = "SELECT COUNT(*) FROM Users WHERE lower(Email)=lower(@email) AND Id<>@id";
        Add(duplicate, "@email", email.Trim());
        Add(duplicate, "@id", userId);
        if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0) return false;

        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Users SET DisplayName=@displayName, Email=@email WHERE Id=@id";
        Add(command, "@displayName", displayName.Trim());
        Add(command, "@email", email.Trim().ToLowerInvariant());
        Add(command, "@id", userId);
        command.ExecuteNonQuery();
        return true;
    }

    public void UpdatePassword(int userId, string passwordHash)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Users SET PasswordHash=@passwordHash WHERE Id=@id";
        Add(command, "@passwordHash", passwordHash);
        Add(command, "@id", userId);
        command.ExecuteNonQuery();
    }

    private void EnsureAdmin(string email, string password)
    {
        var existing = FindByEmail(email);
        if (existing is null)
        {
            var id = CreateUser("FitFlow Admin", email, PasswordService.Hash(password));
            if (id.HasValue) SetRole(id.Value, "Admin", true);
            return;
        }

        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Users SET PasswordHash=@passwordHash,IsActive=TRUE WHERE Id=@id";
        Add(command, "@passwordHash", PasswordService.Hash(password));
        Add(command, "@id", existing.Id);
        command.ExecuteNonQuery();
        SetRole(existing.Id, "Admin", true);
    }

    private static int? FindIdByEmail(DbConnection connection, string email)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id FROM Users WHERE lower(Email)=lower(@email)";
        Add(command, "@email", email.Trim());
        var value = command.ExecuteScalar();
        return value is null || value is DBNull ? null : Convert.ToInt32(value);
    }

    private static string[] GetRoles(DbConnection connection, int userId)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT r.Name FROM Roles r INNER JOIN UserRoles ur ON ur.RoleId=r.Id WHERE ur.UserId=@userId ORDER BY r.Name";
        Add(command, "@userId", userId);
        using var reader = command.ExecuteReader();
        var roles = new List<string>();
        while (reader.Read()) roles.Add(reader.GetString(0));
        return roles.ToArray();
    }

    private static void Add(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
