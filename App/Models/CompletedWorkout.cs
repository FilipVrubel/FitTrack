using System;

namespace App.Models;

public class CompletedWorkout
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime Date { get; set; }
    public bool IsDone { get; set; }
}