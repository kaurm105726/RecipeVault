using SQLite;

namespace RecipeVault.Models;

/// <summary>
/// Represents a single recipe stored in the local SQLite database.
/// </summary>
[Table("Recipes")]
public class Recipe
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Ingredients stored as a newline-separated string for simplicity.
    /// Displayed as a list in the UI by splitting on '\n'.
    /// </summary>
    public string Ingredients { get; set; } = string.Empty;

    /// <summary>
    /// Step-by-step instructions stored as a newline-separated string.
    /// </summary>
    public string Steps { get; set; } = string.Empty;

    public string Category { get; set; } = "General";

    /// <summary>
    /// Cooking time in minutes, bound to a Slider in the UI.
    /// </summary>
    public int CookingTimeMinutes { get; set; } = 30;

    /// <summary>
    /// Difficulty rating 1–5, bound to a Picker in the UI.
    /// </summary>
    public int Difficulty { get; set; } = 1;

    public bool IsFavourite { get; set; } = false;

    /// <summary>
    /// Stored as UTC ticks for reliable cross-platform SQLite serialisation.
    /// </summary>
    public long CreatedAtTicks { get; set; } = DateTime.UtcNow.Ticks;

    [Ignore]
    public DateTime CreatedAt
    {
        get => new DateTime(CreatedAtTicks, DateTimeKind.Utc).ToLocalTime();
        set => CreatedAtTicks = value.ToUniversalTime().Ticks;
    }

    // ── Computed display helpers (not persisted) ──────────────────────────

    [Ignore]
    public string DifficultyLabel => Difficulty switch
    {
        1 => "⭐ Very Easy",
        2 => "⭐⭐ Easy",
        3 => "⭐⭐⭐ Medium",
        4 => "⭐⭐⭐⭐ Hard",
        5 => "⭐⭐⭐⭐⭐ Expert",
        _ => "Unknown"
    };

    [Ignore]
    public string CookingTimeLabel =>
        CookingTimeMinutes < 60
            ? $"{CookingTimeMinutes} min"
            : $"{CookingTimeMinutes / 60}h {CookingTimeMinutes % 60}m";
}