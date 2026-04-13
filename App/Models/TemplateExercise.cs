namespace App.Models;

public class TemplateExercise
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public string Name { get; set; }

    public Template Template { get; set; }
}