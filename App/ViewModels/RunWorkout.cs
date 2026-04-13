using System;
namespace App.ViewModels.Workout;


public class RunWorkoutViewModel : WorkoutBase
{
    
    public decimal DistanceKm { get; set; }
    public TimeSpan Duration { get; set; }
    public TimeSpan Pace { get; set; }
}