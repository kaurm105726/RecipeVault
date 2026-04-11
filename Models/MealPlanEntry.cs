using SQLite;

namespace RecipeVault.Models;

/// <summary>
/// Represents a recipe assigned to a specific day and meal slot in the planner.
/// </summary>
[Table("MealPlanEntries")]
public class MealPlanEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to Recipe.Id. Stored manually (no FK enforcement in SQLite-net).
    /// </summary>
    [NotNull]
    public int RecipeId { get; set; }

    /// <summary>
    /// Day of the week (0 = Monday … 6 = Sunday).
    /// </summary>
    public int DayOfWeek { get; set; }

    /// <summary>
    /// Meal slot: "Breakfast", "Lunch" or "Dinner".
    /// </summary>
    public string MealSlot { get; set; } = "Dinner";

    // ── Denormalised display fields (kept in sync on save) ────────────────

    /// <summary>
    /// Cached recipe title so the planner can display without a JOIN.
    /// </summary>
    public string RecipeTitle { get; set; } = string.Empty;

    [Ignore]
    public string DayName => DayOfWeek switch
    {
        0 => "Monday",
        1 => "Tuesday",
        2 => "Wednesday",
        3 => "Thursday",
        4 => "Friday",
        5 => "Saturday",
        6 => "Sunday",
        _ => "Unknown"
    };
}