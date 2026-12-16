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
}

public sealed class Exercise
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required, StringLength(40)] public string MuscleGroup { get; set; } = "";
    [Required, StringLength(30)] public string Difficulty { get; set; } = "";
    [Range(1, 180)] public int DurationMinutes { get; set; } = 20;
    public bool IsFavorite { get; set; }
}

public sealed class DashboardViewModel
{
    public int PlanCount { get; set; }
    public int ExerciseCount { get; set; }
    public int FavoriteCount { get; set; }
    public int TotalMinutes { get; set; }
    public IReadOnlyList<WorkoutPlan> Plans { get; set; } = [];
}
