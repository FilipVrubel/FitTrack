using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App.Models;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace App.ViewModels;

public partial class SignUpViewModel : ViewModelBase
{
    [ObservableProperty] private string email;
    [ObservableProperty] private string password;
    [ObservableProperty] private string statusMessage;
    
    private readonly MainWindowViewModel _main;

    public SignUpViewModel(MainWindowViewModel main)
    {
        _main = main;
    }
    
    
    [RelayCommand]
    private async Task SignUpAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            StatusMessage = "Please fill all fields";
            return;
        }
        
        var factory = new FitTrackContextFactory();
        using var context = factory.CreateDbContext(Array.Empty<string>());

        // Check if user already exists
        var existingUser = await context.Users
            .FirstOrDefaultAsync(u => u.Email == Email);

        if (existingUser != null)
        {
            StatusMessage = "User already exists.";
            return;
        }
        
        (byte[] hash, byte[] salt) = await Task.Run(() =>
        {
            PasswordHasher.CreatePasswordHash(Password, out var h, out var s);
            return (h, s);
        });
        
        var newUser = new User
        {
            Email = Email,
            PasswordHash = hash,
            PasswordSalt = salt,
        };

        context.Users.Add(newUser);
        await context.SaveChangesAsync();

        _main.LoggedUser = newUser;
        _main.ShowHomePage();
    }

    [RelayCommand]
    private void ShowLogin()
    {
        _main.ShowLogin();
    }
}