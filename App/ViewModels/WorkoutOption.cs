
namespace App.ViewModels;

public interface IWorkoutOption
{
    string Name { get; }
}

public class TemplateViewModel : IWorkoutOption
{
    public string Name { get; set; }
    public int Id { get; set; }
    public int UserId { get; set; }
}

public class RunOption : IWorkoutOption
{
    public string Name => "Run";
}

public class RestOption : IWorkoutOption
{
    public string Name => "Rest Day";
}