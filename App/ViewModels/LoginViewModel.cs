using System;   
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using App.Models;
using Microsoft.EntityFrameworkCore;

namespace App.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty]
    private string? email;

    [ObservableProperty]
    private string password;

    [ObservableProperty]
    private string statusMessage;
    
    private readonly MainWindowViewModel _main;

    public LoginViewModel(MainWindowViewModel main)
    {
        _main = main;
    }

    [RelayCommand]
    private void GoToSignUp()
    {
        _main.ShowSignUp();
    }
    
    [RelayCommand]
    private async Task LoginAsync()
    { 
        var factory = new FitTrackContextFactory();
        using var context = factory.CreateDbContext(Array.Empty<string>());

        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Email == Email);

        if (user == null)
        {
            StatusMessage = "User not found.";
            return;
        }

        if (!PasswordHasher.VerifyPassword(Password, user.PasswordHash, user.PasswordSalt))
        {
            StatusMessage = "Incorrect password.";
            return;
        }

        StatusMessage = "Login successful!";
    }
}