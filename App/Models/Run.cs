using System;

namespace App.Models;

public class Run
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public decimal DistanceKm { get; set; }
    public TimeSpan Duration { get; set; }
    public TimeSpan Pace { get; set; }

    public Workout? Workout { get; set; }
}