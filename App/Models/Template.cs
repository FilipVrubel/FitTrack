using System.Collections.Generic;

namespace App.Models;

public class Template
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
    public List<TemplateExercise> Exercises { get; set; }
}