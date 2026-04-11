using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using RecipeVault.Models;
using RecipeVault.Services;
using RecipeVault.Views;

namespace RecipeVault.ViewModels;

/// <summary>
/// ViewModel for the Favourites tab.
/// Shares the same DatabaseService singleton injected via DI.
/// </summary>
// Loads all recipes marked as favourite from the database
// Removes a recipe from favourites on left swipe gesture

public partial class FavouritesViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private ObservableCollection<Recipe> _favourites = [];
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private bool _isEmpty;

    public FavouritesViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadFavouritesAsync()
    {
        IsLoading = true;
        var favs = await _db.GetFavouriteRecipesAsync();
        Favourites = new ObservableCollection<Recipe>(favs);
        IsEmpty = Favourites.Count == 0;
        IsLoading = false;
    }

    [RelayCommand]
    private async Task OpenRecipeAsync(Recipe recipe)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(RecipeDetailPage)}?RecipeId={recipe.Id}");
    }

    /// <summary>
    /// Removes a recipe from favourites directly from this tab.
    /// </summary>
    [RelayCommand]
    private async Task UnfavouriteAsync(Recipe recipe)
    {
        recipe.IsFavourite = false;
        await _db.SaveRecipeAsync(recipe);
        Favourites.Remove(recipe);
        IsEmpty = Favourites.Count == 0;
    }
}
