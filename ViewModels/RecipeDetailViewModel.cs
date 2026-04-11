using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipeVault.Models;
using RecipeVault.Services;

namespace RecipeVault.ViewModels;

/// <summary>
/// ViewModel for the Add / Edit recipe detail page.
/// Implements IQueryAttributable so it can receive the RecipeId
/// passed via Shell query parameters (e.g. ?RecipeId=5).
/// </summary>
// Handles both adding a new recipe and editing an existing one
// Saves recipe title, ingredients, steps, category and cooking time
// Uses a Slider to capture difficulty rating from the user
// Marks recipe as favourite using a Switch control

public partial class RecipeDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _db;

    // ── Observable Properties ─────────────────────────────────────────────

    [ObservableProperty] private int _recipeId;
    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private string _ingredients = string.Empty;
    [ObservableProperty] private string _steps = string.Empty;
    [ObservableProperty] private string _selectedCategory = "General";
    [ObservableProperty] private int _cookingTimeMinutes = 30;
    [ObservableProperty] private int _difficulty = 1;
    [ObservableProperty] private bool _isFavourite;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _pageTitle = "New Recipe";

    public List<string> Categories { get; } =
        ["Breakfast", "Italian", "Indian", "Vegetarian", "Dessert", "General"];

    public List<int> DifficultyOptions { get; } = [1, 2, 3, 4, 5];

    public List<int> CookingTimeOptions { get; } =
        Enumerable.Range(1, 24).Select(i => i * 5).ToList(); // 5, 10, 15 … 120 min

    public RecipeDetailViewModel(DatabaseService db)
    {
        _db = db;
    }

    // ── IQueryAttributable ────────────────────────────────────────────────

    /// <summary>
    /// Receives navigation parameters from Shell. Called automatically when
    /// the page is navigated to with query string parameters.
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("RecipeId", out var idObj) &&
            int.TryParse(idObj?.ToString(), out int id) && id > 0)
        {
            RecipeId = id;
            LoadRecipeCommand.ExecuteAsync(null);
        }
    }

    // ── Commands ──────────────────────────────────────────────────────────

    [RelayCommand]
    private async Task LoadRecipeAsync()
    {
        if (RecipeId == 0) return;
        IsLoading = true;
        PageTitle = "Edit Recipe";

        var recipe = await _db.GetRecipeByIdAsync(RecipeId);
        if (recipe is not null)
        {
            Title = recipe.Title;
            Description = recipe.Description;
            Ingredients = recipe.Ingredients;
            Steps = recipe.Steps;
            SelectedCategory = recipe.Category;
            CookingTimeMinutes = recipe.CookingTimeMinutes;
            Difficulty = recipe.Difficulty;
            IsFavourite = recipe.IsFavourite;
        }
        IsLoading = false;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            await Shell.Current.DisplayAlert("Validation", "Please enter a recipe title.", "OK");
            return;
        }

        var recipe = new Recipe
        {
            Id = RecipeId,
            Title = Title.Trim(),
            Description = Description.Trim(),
            Ingredients = Ingredients.Trim(),
            Steps = Steps.Trim(),
            Category = SelectedCategory,
            CookingTimeMinutes = CookingTimeMinutes,
            Difficulty = Difficulty,
            IsFavourite = IsFavourite
        };

        await _db.SaveRecipeAsync(recipe);
        await Shell.Current.GoToAsync("..");  // Navigate back
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
