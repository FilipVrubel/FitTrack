namespace App.Models;

public class Run
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public float DistanceKm { get; set; }
    public int DurationSeconds { get; set; }
    public float PacePerKm { get; set; }

    public Workout? Workout { get; set; }
}