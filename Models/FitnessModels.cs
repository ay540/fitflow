using System.ComponentModel.DataAnnotations;

namespace PipWebApp.Models;

public sealed class WorkoutPlan
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required, StringLength(40)] public string Goal { get; set; } = "";
    [Required, StringLength(30)] public string Level { get; set; } = "";
    [Range(1, 52)] public int DurationWeeks { get; set; } = 4;
    [StringLength(500)] public string Description { get; set; } = "";
    public int ExerciseCount { get; set; }
    public int[] ExerciseIds { get; set; } = [];
    public IReadOnlyList<Exercise> AvailableExercises { get; set; } = [];
    public List<PlanExerciseConfig> ExerciseItems { get; set; } = [];
    public int? OwnerUserId { get; set; }
    public bool CanEdit { get; set; }
}

public sealed class Exercise
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required, StringLength(40)] public string MuscleGroup { get; set; } = "";
    [Required, StringLength(30)] public string Difficulty { get; set; } = "";
    [Range(1, 180)] public int DurationMinutes { get; set; } = 20;
    public bool IsFavorite { get; set; }
    public string Instructions { get; set; } = "";
    public string Tips { get; set; } = "";
    public int TargetSets { get; set; } = 3;
    public int TargetRepetitions { get; set; } = 10;
    public int RestSeconds { get; set; } = 60;
}

public sealed class DashboardViewModel
{
    public int PlanCount { get; set; }
    public int ExerciseCount { get; set; }
    public int FavoriteCount { get; set; }
    public int TotalMinutes { get; set; }
    public IReadOnlyList<WorkoutPlan> Plans { get; set; } = [];
}

public sealed class WorkoutSession
{
    public int Id { get; set; }
    public int PlanId { get; set; }
    public string PlanName { get; set; } = "";
    public string Status { get; set; } = "planned";
    public DateTime? ScheduledFor { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int ExerciseCount { get; set; }
    public int CompletedExerciseCount { get; set; }
}

public sealed class SessionExercise
{
    public int ExerciseId { get; set; }
    public int Position { get; set; }
    public string Name { get; set; } = "";
    public string Instructions { get; set; } = "";
    public string Tips { get; set; } = "";
    public string MuscleGroup { get; set; } = "";
    public string Difficulty { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int TargetSets { get; set; }
    public int TargetRepetitions { get; set; }
    public int WorkSeconds { get; set; }
    public int RestSeconds { get; set; }
    public bool Completed { get; set; }
    public int Repetitions { get; set; }
    public decimal? WeightKg { get; set; }
}

public sealed class WorkoutSessionDetails
{
    public WorkoutSession Session { get; set; } = new();
    public IReadOnlyList<SessionExercise> Exercises { get; set; } = [];
}

public sealed class ExerciseDetailsViewModel
{
    public Exercise Exercise { get; set; } = new();
    public int? SessionId { get; set; }
    public bool CanLogResult { get; set; }
}

public sealed class PlanExerciseConfig
{
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = "";
    public string MuscleGroup { get; set; } = "";
    public string Difficulty { get; set; } = "";
    public bool Selected { get; set; }
    public int Position { get; set; }
    public string CustomName { get; set; } = "";
    public string Instructions { get; set; } = "";
    public string Tips { get; set; } = "";
    public int TargetSets { get; set; } = 3;
    public int TargetRepetitions { get; set; } = 10;
    public int WorkSeconds { get; set; } = 60;
    public int RestSeconds { get; set; } = 60;
}

public sealed class WorkoutCalendarDay
{
    public DateTime Date { get; set; }
    public IReadOnlyList<WorkoutSession> Sessions { get; set; } = [];
}

public sealed class WorkoutCalendarViewModel
{
    public DateTime WeekStart { get; set; }
    public IReadOnlyList<WorkoutCalendarDay> Days { get; set; } = [];
    public IReadOnlyList<WorkoutPlan> Plans { get; set; } = [];
}
