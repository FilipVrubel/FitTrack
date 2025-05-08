namespace App.Models;

public class GymSet
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public string ExerciseName { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }

    public Workout? Workout { get; set; }
}
