
using System;

namespace App.Models;
public class PlannedWorkout
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public WorkoutType Type { get; set; }

    public int? TemplateId { get; set; }
    public Template? Template { get; set; }

    public DateTime WeekStartDate { get; set; }
}