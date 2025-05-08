using System;
using System.Collections.Generic;
namespace App.Models;

public class Workout
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; }
    public string? Notes { get; set; }

    public List<GymSet>? Exercises { get; set; }
    public Run? Run { get; set; }
    public User? User { get; set; }
}