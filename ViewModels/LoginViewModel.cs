using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipeVault.Services;

namespace RecipeVault.ViewModels;

/// <summary>
/// ViewModel for the Login page.
/// Handles user authentication against the local SQLite database.
/// Injected via DI — registered as Transient in MauiProgram.cs.
/// </summary>
// Validates username and password fields before attempting login
// Authenticates user credentials against the local SQLite database
// Navigates to the Recipes page upon successful authentication

public partial class LoginViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private bool _hasError;

    public LoginViewModel(DatabaseService db)
    {
        _db = db;
    }

    /// <summary>
    /// Validates credentials against the SQLite Users table.
    /// On success navigates to the main app shell.
    /// </summary>
    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter your username and password.";
            HasError = true;
            return;
        }

        IsLoading = true;
        HasError = false;

        var user = await _db.GetUserAsync(Username, Password);

        if (user is not null)
        {
            // Store logged in username in preferences
            Preferences.Set("LoggedInUser", user.Username);

            // Navigate to main app
            Application.Current!.MainPage = new AppShell();
        }
        else
        {
            ErrorMessage = "Invalid username or password. Please try again.";
            HasError = true;
        }

        IsLoading = false;
    }

    [RelayCommand]
    private async Task GoToRegisterAsync()
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }
}
