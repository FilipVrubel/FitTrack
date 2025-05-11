using System;
using System.Reflection.Metadata;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using App.Models;
using App.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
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
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            StatusMessage = "Please fill all fields";
            return;
        }
        
        var factory = new FitTrackContextFactory();
        await using var context = factory.CreateDbContext(Array.Empty<string>());

        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Email == Email);

        if (user == null)
        {
            StatusMessage = "User not found.";
            return;
        }

        if (!(await Task.Run(() => PasswordHasher.VerifyPassword(Password, user.PasswordHash, user.PasswordSalt))))
        {
            StatusMessage = "Incorrect password.";
        }
        else
        {
            _main.LoggedUser = user;
            _main.ShowHomePage();
        }
    }

    [RelayCommand]
    private void ShowSignUp()
    {
        _main.ShowSignUp();
    }
}