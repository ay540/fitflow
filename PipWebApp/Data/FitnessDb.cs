using Microsoft.Data.Sqlite;
using PipWebApp.Models;

namespace PipWebApp.Data;

public sealed class FitnessDb
{
    private readonly Database _database;

    public FitnessDb(Database database) => _database = database;

    public void Initialize()
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS WorkoutPlans (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Goal TEXT NOT NULL,
                Level TEXT NOT NULL,
                DurationWeeks INTEGER NOT NULL,
                Description TEXT NOT NULL DEFAULT ''
            );
            CREATE TABLE IF NOT EXISTS Exercises (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                MuscleGroup TEXT NOT NULL,
                Difficulty TEXT NOT NULL,
                DurationMinutes INTEGER NOT NULL,
                IsFavorite INTEGER NOT NULL DEFAULT 0
            );
            CREATE TABLE IF NOT EXISTS PlanExercises (
                PlanId INTEGER NOT NULL,
                ExerciseId INTEGER NOT NULL,
                PRIMARY KEY (PlanId, ExerciseId),
                FOREIGN KEY (PlanId) REFERENCES WorkoutPlans(Id) ON DELETE CASCADE,
                FOREIGN KEY (ExerciseId) REFERENCES Exercises(Id) ON DELETE CASCADE
            );
            """;
        command.ExecuteNonQuery();

        using var count = connection.CreateCommand();
        count.CommandText = "SELECT COUNT(*) FROM WorkoutPlans";
        if (Convert.ToInt32(count.ExecuteScalar()) > 0) return;

        using var seed = connection.CreateCommand();
        seed.CommandText = """
            INSERT INTO Exercises(Name, MuscleGroup, Difficulty, DurationMinutes, IsFavorite) VALUES
            ('Силовая база', 'Все тело', 'Средний', 35, 1),
            ('Мобильность плеч', 'Плечи', 'Начальный', 15, 0),
            ('Интервальный бег', 'Кардио', 'Продвинутый', 30, 1),
            ('Растяжка после тренировки', 'Гибкость', 'Начальный', 12, 0);
            INSERT INTO WorkoutPlans(Name, Goal, Level, DurationWeeks, Description) VALUES
            ('Старт без перегрузки', 'Общая форма', 'Начальный', 4, 'Мягкий план для возвращения к регулярным занятиям.'),
            ('Сильное тело', 'Сила', 'Средний', 8, 'Три тренировки в неделю с постепенным увеличением нагрузки.'),
            ('Выносливость 5K', 'Кардио', 'Продвинутый', 6, 'Интервалы и восстановление для подготовки к забегу.');
            INSERT INTO PlanExercises(PlanId, ExerciseId) VALUES (1, 1), (1, 2), (1, 4), (2, 1), (2, 2), (3, 3), (3, 4);
            """;
        seed.ExecuteNonQuery();
    }

    public IReadOnlyList<WorkoutPlan> GetPlans(string? query = null)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT p.Id, p.Name, p.Goal, p.Level, p.DurationWeeks, p.Description,
                   COUNT(pe.ExerciseId) AS ExerciseCount
            FROM WorkoutPlans p LEFT JOIN PlanExercises pe ON pe.PlanId = p.Id
            WHERE ($query = '' OR p.Name LIKE $pattern OR p.Goal LIKE $pattern)
            GROUP BY p.Id ORDER BY p.Id DESC;
            """;
        var term = query?.Trim() ?? "";
        command.Parameters.AddWithValue("$query", term);
        command.Parameters.AddWithValue("$pattern", $"%{term}%");
        using var reader = command.ExecuteReader();
        var result = new List<WorkoutPlan>();
        while (reader.Read()) result.Add(ReadPlan(reader));
        return result;
    }

    public WorkoutPlan? GetPlan(int id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT p.Id, p.Name, p.Goal, p.Level, p.DurationWeeks, p.Description, COUNT(pe.ExerciseId) FROM WorkoutPlans p LEFT JOIN PlanExercises pe ON pe.PlanId=p.Id WHERE p.Id=$id GROUP BY p.Id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadPlan(reader) : null;
    }

    public int SavePlan(WorkoutPlan plan)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = plan.Id == 0
            ? "INSERT INTO WorkoutPlans(Name,Goal,Level,DurationWeeks,Description) VALUES($name,$goal,$level,$weeks,$description); SELECT last_insert_rowid();"
            : "UPDATE WorkoutPlans SET Name=$name,Goal=$goal,Level=$level,DurationWeeks=$weeks,Description=$description WHERE Id=$id; SELECT $id;";
        command.Parameters.AddWithValue("$id", plan.Id);
        command.Parameters.AddWithValue("$name", plan.Name.Trim());
        command.Parameters.AddWithValue("$goal", plan.Goal.Trim());
        command.Parameters.AddWithValue("$level", plan.Level.Trim());
        command.Parameters.AddWithValue("$weeks", plan.DurationWeeks);
        command.Parameters.AddWithValue("$description", plan.Description?.Trim() ?? "");
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void DeletePlan(int id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM WorkoutPlans WHERE Id=$id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<Exercise> GetExercises(string? query = null)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id,Name,MuscleGroup,Difficulty,DurationMinutes,IsFavorite FROM Exercises WHERE ($query='' OR Name LIKE $pattern OR MuscleGroup LIKE $pattern) ORDER BY IsFavorite DESC, Name";
        var term = query?.Trim() ?? "";
        command.Parameters.AddWithValue("$query", term);
        command.Parameters.AddWithValue("$pattern", $"%{term}%");
        using var reader = command.ExecuteReader();
        var result = new List<Exercise>();
        while (reader.Read()) result.Add(new Exercise { Id = reader.GetInt32(0), Name = reader.GetString(1), MuscleGroup = reader.GetString(2), Difficulty = reader.GetString(3), DurationMinutes = reader.GetInt32(4), IsFavorite = reader.GetInt32(5) == 1 });
        return result;
    }

    public void ToggleFavorite(int id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Exercises SET IsFavorite = CASE IsFavorite WHEN 1 THEN 0 ELSE 1 END WHERE Id=$id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public DashboardViewModel GetDashboard()
    {
        using var connection = _database.OpenConnection();
        int Scalar(string sql) { using var c = connection.CreateCommand(); c.CommandText = sql; return Convert.ToInt32(c.ExecuteScalar()); }
        return new DashboardViewModel { PlanCount = Scalar("SELECT COUNT(*) FROM WorkoutPlans"), ExerciseCount = Scalar("SELECT COUNT(*) FROM Exercises"), FavoriteCount = Scalar("SELECT COUNT(*) FROM Exercises WHERE IsFavorite=1"), TotalMinutes = Scalar("SELECT COALESCE(SUM(DurationMinutes),0) FROM Exercises"), Plans = GetPlans() };
    }

    private static WorkoutPlan ReadPlan(SqliteDataReader reader) => new() { Id = reader.GetInt32(0), Name = reader.GetString(1), Goal = reader.GetString(2), Level = reader.GetString(3), DurationWeeks = reader.GetInt32(4), Description = reader.GetString(5), ExerciseCount = reader.GetInt32(6) };
}
