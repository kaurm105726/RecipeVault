using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using RecipeVault.Models;
using RecipeVault.Services;

namespace RecipeVault.ViewModels;

/// <summary>
/// Represents one slot in the weekly planner grid — used by the CollectionView.
/// </summary>
// Loads the weekly meal plan for all seven days
// Assigns a saved recipe to a specific day and meal slot
// Displays Breakfast, Lunch and Dinner slots for each day

public class PlannerSlot
{
    public string DayName { get; set; } = string.Empty;
    public int DayIndex { get; set; }
    public MealPlanEntry? Breakfast { get; set; }
    public MealPlanEntry? Lunch { get; set; }
    public MealPlanEntry? Dinner { get; set; }
}

/// <summary>
/// ViewModel for the Meal Planner tab.
/// </summary>
public partial class MealPlannerViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private List<Recipe> _allRecipes = [];

    [ObservableProperty] private ObservableCollection<PlannerSlot> _weekSlots = [];
    [ObservableProperty] private bool _isLoading;

    // ── Add Entry form state ──────────────────────────────────────────────

    [ObservableProperty] private Recipe? _selectedRecipe;
    [ObservableProperty] private int _selectedDayIndex;
    [ObservableProperty] private string _selectedMealSlot = "Dinner";

    public List<Recipe> AllRecipes => _allRecipes;
    public List<string> MealSlots { get; } = ["Breakfast", "Lunch", "Dinner"];
    public List<string> DayNames { get; } =
        ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

    public MealPlannerViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadPlannerAsync()
    {
        IsLoading = true;

        _allRecipes = await _db.GetAllRecipesAsync();
        OnPropertyChanged(nameof(AllRecipes));

        var entries = await _db.GetMealPlanAsync();

        // Build 7 PlannerSlot objects, one per day
        var slots = new List<PlannerSlot>();
        for (int d = 0; d < 7; d++)
        {
            var dayEntries = entries.Where(e => e.DayOfWeek == d).ToList();
            slots.Add(new PlannerSlot
            {
                DayIndex = d,
                DayName = DayNames[d],
                Breakfast = dayEntries.FirstOrDefault(e => e.MealSlot == "Breakfast"),
                Lunch = dayEntries.FirstOrDefault(e => e.MealSlot == "Lunch"),
                Dinner = dayEntries.FirstOrDefault(e => e.MealSlot == "Dinner")
            });
        }

        WeekSlots = new ObservableCollection<PlannerSlot>(slots);
        IsLoading = false;
    }

    /// <summary>
    /// Adds or replaces a meal plan entry for the selected day + slot.
    /// </summary>
    [RelayCommand]
    private async Task AddToPlannerAsync()
    {
        if (SelectedRecipe is null)
        {
            await Shell.Current.DisplayAlert("No Recipe", "Please select a recipe first.", "OK");
            return;
        }

        var existing = await _db.GetMealPlanAsync();
        var clash = existing.FirstOrDefault(e =>
            e.DayOfWeek == SelectedDayIndex && e.MealSlot == SelectedMealSlot);

        if (clash is not null)
        {
            bool replace = await Shell.Current.DisplayAlert(
                "Replace Meal?",
                $"{DayNames[SelectedDayIndex]} {SelectedMealSlot} already has \"{clash.RecipeTitle}\". Replace it?",
                "Replace", "Cancel");
            if (!replace) return;
            await _db.DeleteMealPlanEntryAsync(clash);
        }

        var entry = new MealPlanEntry
        {
            RecipeId = SelectedRecipe.Id,
            RecipeTitle = SelectedRecipe.Title,
            DayOfWeek = SelectedDayIndex,
            MealSlot = SelectedMealSlot
        };

        await _db.SaveMealPlanEntryAsync(entry);
        await LoadPlannerAsync();
    }

    [RelayCommand]
    private async Task RemoveEntryAsync(MealPlanEntry entry)
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Remove",
            $"Remove \"{entry.RecipeTitle}\" from {entry.DayName} {entry.MealSlot}?",
            "Remove", "Cancel");

        if (!confirmed) return;
        await _db.DeleteMealPlanEntryAsync(entry);
        await LoadPlannerAsync();
    }

    [RelayCommand]
    private async Task ClearWeekAsync()
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Clear Week",
            "Remove all planned meals for this week?",
            "Clear", "Cancel");

        if (!confirmed) return;
        await _db.ClearMealPlanAsync();
        await LoadPlannerAsync();
    }
}
