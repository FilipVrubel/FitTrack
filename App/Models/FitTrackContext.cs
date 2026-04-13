using Microsoft.EntityFrameworkCore;
using App.Models;
using Avalonia.Controls.Documents;
using System;


using Microsoft.EntityFrameworkCore;

namespace App.Models
{
    public class FitTrackContext : DbContext
    {
        public FitTrackContext(DbContextOptions<FitTrackContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<GymSet> GymSets { get; set; }
        public DbSet<Run> Runs { get; set; }
        public DbSet<Template> Templates { get; set; }
        public DbSet<TemplateExercise> TemplateExercises { get; set; }
        public DbSet<PlannedWorkout> PlannedWorkouts { get; set; }
        public DbSet<CompletedWorkout> CompletedWorkouts { get; set; }
        
    }
}
