using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace App.Models;

public class FitTrackContextFactory : IDesignTimeDbContextFactory<FitTrackContext>
{
    public FitTrackContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FitTrackContext>();

        var dbFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        Directory.CreateDirectory(dbFolder); // This ensures the folder exists

        var dbPath = Path.Combine(dbFolder, "fittrack.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");

        return new FitTrackContext(optionsBuilder.Options);
    }
}
