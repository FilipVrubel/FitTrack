using System;

namespace App.ViewModels.Workout;

public abstract class WorkoutBase
{
    public DateTime Date { get; set; }
    public string Type { get; set; }
}