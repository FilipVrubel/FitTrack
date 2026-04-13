using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Avalonia;
using App.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using App.ExtensionMethods;
using Microsoft.EntityFrameworkCore;

namespace App.ViewModels;

public partial class ProgressViewModel : ViewModelBase
{
    private readonly FitTrackContext context;

    public List<string> WorkoutTypes { get; } = ["Run", "Gym"];

    public List<string> TimePeriods { get; } = ["Week", "Month", "Year", "All Time"];
    
    [ObservableProperty]
    private string selectedWorkoutType = "Run";

    [ObservableProperty]
    private string selectedExercise = "Run";

    [ObservableProperty] private string selectedMetric;

    [ObservableProperty] private string selectedTimePeriod;
    

    public List<string> Exercises { get; private set; } = new();

    public List<string> AvailableMetrics { get; private set; } = new();

    public ISeries[] Series { get; private set; } = [];

    public Axis[] XAxes { get; private set; } = [];

    private User _loggedUser;

    public ProgressViewModel( User loggedUser)
    {
        var factory = new FitTrackContextFactory();
        context = factory.CreateDbContext([]);
        _loggedUser = loggedUser;

        UpdateExerciseList();
        UpdateMetricList();
        SelectedExercise = Exercises.FirstOrDefault();
        SelectedMetric = AvailableMetrics.FirstOrDefault();
        SelectedTimePeriod = TimePeriods.FirstOrDefault();
        UpdateChart();

        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SelectedWorkoutType))
            {
                UpdateExerciseList();
                UpdateMetricList();
                SelectedExercise = Exercises.FirstOrDefault();
                SelectedMetric = AvailableMetrics.FirstOrDefault();
            }

            if (e.PropertyName == nameof(SelectedTimePeriod) 
                || e.PropertyName == nameof(SelectedExercise) 
                || e.PropertyName == nameof(SelectedMetric))
            {
                UpdateChart();
            }
        };
    }

    private void UpdateExerciseList()
    {
        if (SelectedWorkoutType == "Run")
        {
            Exercises = ["Run"];
        }
        else
        {
            Exercises = context.GymSets
                .Include(g => g.Workout)
                .Where(g => g.Workout != null && g.Workout.UserId == _loggedUser.Id)
                .Select(g => g.ExerciseName)
                .Distinct()
                .OrderBy(name => name)
                .ToList();
        }

        OnPropertyChanged(nameof(Exercises));
    }

    private void UpdateMetricList()
    {
        AvailableMetrics = SelectedWorkoutType == "Run"
            ? ["Distance", "Duration", "Pace"]
            : ["Weight"];

        OnPropertyChanged(nameof(AvailableMetrics));
    }

    private void UpdateChart()
    {
        
        if (string.IsNullOrWhiteSpace(SelectedExercise) || string.IsNullOrWhiteSpace(SelectedMetric))
            return;
        
        if (SelectedWorkoutType == "Run")
        {
            var rawData = context.Workouts
                .Where(w => w.UserId == _loggedUser.Id && w.Run != null)
                .ApplyTimePeriodFilter(SelectedTimePeriod)
                .OrderBy(w => w.Date)
                .Select(w => new { w.Date, w.Run })
                .ToList();

            var data = rawData
                .Select(w => (w.Date, Value: SelectedMetric switch
                {
                    "Distance" => (double)Math.Round(w.Run!.DistanceKm, 2),
                    "Duration" => Math.Round(w.Run!.Duration.TotalMinutes, 2),
                    "Pace" => Math.Round(w.Run!.Pace.TotalMinutes, 2),
                    _ => 0
                }))
                .ToList();
            
            ApplyChartData(data);
        }
        else
        {
            var rawData = context.Workouts
                .Where(w => w.Exercises != null && w.UserId == _loggedUser.Id)
                .ApplyTimePeriodFilter(SelectedTimePeriod)
                .Join(context.GymSets, 
                    w=> w.Id, 
                    g => g.WorkoutId,
                    (w, g) => new
                    {
                        w.Date,
                        g.ExerciseName,
                        g.Weight
                    })
                .Where(g => g.ExerciseName == SelectedExercise)
                .OrderBy(data => data.Date)
                .ToList();

            var data = rawData
                .Select(s => (s.Date, (double)s.Weight))
                .ToList();
            
            ApplyChartData(data);
        }
    }

    private void ApplyChartData(List<(DateTime Date, double Value)> data)
    {
        Series = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = data.Select(d => d.Value).ToList(),
                Fill = null
            }
        };

        XAxes = new Axis[]
        {
            new Axis
            {
                Labels = data.Select(d => d.Date.ToShortDateString()).ToList(),
                LabelsRotation = 15
            }
        };

        OnPropertyChanged(nameof(Series));
        OnPropertyChanged(nameof(XAxes));
    }
    
}
