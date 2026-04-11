using SQLite;

namespace RecipeVault.Models;

/// <summary>
/// Represents a user account stored in the local SQLite database.
/// Used for local authentication without requiring any cloud service.
/// </summary>
[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Unique]
    public string Username { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public long CreatedAtTicks { get; set; } = DateTime.UtcNow.Ticks;
}