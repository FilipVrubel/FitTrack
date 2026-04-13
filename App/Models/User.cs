using System.Collections.Generic;
namespace App.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; }
    public byte[] PasswordHash { get; set; }
    public byte[] PasswordSalt { get; set; }
    
    public List<Workout> Workouts { get; set; } = new();
    public List<Template> Templates { get; set; } = new();
}