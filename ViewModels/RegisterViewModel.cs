using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipeVault.Models;
using RecipeVault.Services;

namespace RecipeVault.ViewModels;

/// <summary>
/// ViewModel for the Register page.
/// Creates a new user account in the local SQLite database.
/// </summary>
// Registers a new user account in the local SQLite database
// Validates that all fields are filled before registration
// Navigates back to Login page after successful registration

public partial class RegisterViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private string _fullName = string.Empty;
    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _confirmPassword = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private bool _hasError;

    public RegisterViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        HasError = false;

        // Validation
        if (string.IsNullOrWhiteSpace(FullName) ||
            string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please fill in all fields.";
            HasError = true;
            return;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Passwords do not match.";
            HasError = true;
            return;
        }

        if (Password.Length < 4)
        {
            ErrorMessage = "Password must be at least 4 characters.";
            HasError = true;
            return;
        }

        IsLoading = true;

        // Check if username already exists
        var existing = await _db.GetUserByUsernameAsync(Username);
        if (existing is not null)
        {
            ErrorMessage = "Username already exists. Please choose another.";
            HasError = true;
            IsLoading = false;
            return;
        }

        // Create new user
        var user = new User
        {
            FullName = FullName.Trim(),
            Username = Username.Trim().ToLower(),
            Password = Password
        };

        await _db.SaveUserAsync(user);

        IsLoading = false;

        await Shell.Current.DisplayAlert(
            "Success!",
            "Account created successfully. Please login.",
            "OK");

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
