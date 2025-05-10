using System.Collections.Generic;
using App.Models;

namespace App.ViewModels.Workout;

public class GymWorkoutViewModel : WorkoutBase
{
    public List<GymSet> Exercises { get; set; } = new();
}