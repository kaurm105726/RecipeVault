using SQLite;
using RecipeVault.Models;

namespace RecipeVault.Services;

/// <summary>
/// Singleton service that owns the SQLite connection and exposes all CRUD operations.
/// Registered in MauiProgram.cs via builder.Services.AddSingleton so the same
/// connection is shared across all ViewModels (Dependency Injection / IoC pattern).
///
/// Lazy async initialisation pattern adapted from:
/// https://github.com/praeclarum/sqlite-net/wiki/Getting-Started
/// </summary>
public class DatabaseService
{
    private SQLiteAsyncConnection? _db;
    private bool _initialised;

    private static readonly string DbPath =
        Path.Combine(FileSystem.AppDataDirectory, "recipevault.db3");

    /// <summary>
    /// Ensures the database file and tables exist before any operation.
    /// Called at the top of every public method (guard pattern).
    /// </summary>
    private async Task InitAsync()
    {
        if (_initialised) return;

        _db = new SQLiteAsyncConnection(
            DbPath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        await _db.CreateTableAsync<Recipe>();
        await _db.CreateTableAsync<MealPlanEntry>();
        await _db.CreateTableAsync<RecipeVault.Models.User>();

        // Seed sample data on first run so the app looks populated
        if (await _db.Table<Recipe>().CountAsync() == 0)
            await SeedAsync();

        _initialised = true;
    }

    // ── Recipe CRUD ──────────────────────────────────────────────────────────

    public async Task<List<Recipe>> GetAllRecipesAsync()
    {
        await InitAsync();
        return await _db!.Table<Recipe>()
                         .OrderByDescending(r => r.CreatedAtTicks)
                         .ToListAsync();
    }

    public async Task<List<Recipe>> GetFavouriteRecipesAsync()
    {
        await InitAsync();
        return await _db!.Table<Recipe>()
                         .Where(r => r.IsFavourite)
                         .OrderBy(r => r.Title)
                         .ToListAsync();
    }

    public async Task<List<Recipe>> SearchRecipesAsync(string query)
    {
        await InitAsync();
        string q = query.ToLower();
        return await _db!.Table<Recipe>()
                         .Where(r => r.Title.ToLower().Contains(q) ||
                                     r.Category.ToLower().Contains(q))
                         .ToListAsync();
    }

    public async Task<Recipe?> GetRecipeByIdAsync(int id)
    {
        await InitAsync();
        return await _db!.FindAsync<Recipe>(id);
    }

    public async Task<int> SaveRecipeAsync(Recipe recipe)
    {
        await InitAsync();
        return recipe.Id == 0
            ? await _db!.InsertAsync(recipe)
            : await _db!.UpdateAsync(recipe);
    }

    public async Task<int> DeleteRecipeAsync(Recipe recipe)
    {
        await InitAsync();
        // Also remove any meal plan entries referencing this recipe
        var entries = await _db!.Table<MealPlanEntry>()
                                .Where(e => e.RecipeId == recipe.Id)
                                .ToListAsync();
        foreach (var e in entries)
            await _db.DeleteAsync(e);

        return await _db.DeleteAsync(recipe);
    }

    // ── Meal Plan CRUD ───────────────────────────────────────────────────────

    public async Task<List<MealPlanEntry>> GetMealPlanAsync()
    {
        await InitAsync();
        return await _db!.Table<MealPlanEntry>()
                         .OrderBy(e => e.DayOfWeek)
                         .ToListAsync();
    }

    public async Task<int> SaveMealPlanEntryAsync(MealPlanEntry entry)
    {
        await InitAsync();
        return entry.Id == 0
            ? await _db!.InsertAsync(entry)
            : await _db!.UpdateAsync(entry);
    }

    public async Task<int> DeleteMealPlanEntryAsync(MealPlanEntry entry)
    {
        await InitAsync();
        return await _db!.DeleteAsync(entry);
    }

    public async Task ClearMealPlanAsync()
    {
        await InitAsync();
        await _db!.DeleteAllAsync<MealPlanEntry>();
    }

    // ── Seed Data ────────────────────────────────────────────────────────────

    /// <summary>
    /// Seeds a handful of sample recipes so the app is not empty on first launch.
    /// </summary>
    private async Task SeedAsync()
    {
        var samples = new List<Recipe>
        {
            new Recipe
            {
                Title = "Classic Spaghetti Bolognese",
                Description = "A hearty Italian meat sauce served over spaghetti.",
                Category = "Italian",
                CookingTimeMinutes = 45,
                Difficulty = 2,
                IsFavourite = true,
                Ingredients = "400g spaghetti\n500g beef mince\n1 onion, diced\n2 garlic cloves\n400g tinned tomatoes\n2 tbsp tomato purée\n1 tsp mixed herbs\nSalt & pepper\nParmesan to serve",
                Steps = "1. Cook spaghetti according to packet instructions.\n2. Fry onion in olive oil until soft, about 5 minutes.\n3. Add garlic and mince; brown for 8 minutes.\n4. Stir in tomato purée, tinned tomatoes and herbs.\n5. Simmer on low heat for 20 minutes, stirring occasionally.\n6. Season with salt and pepper.\n7. Serve over spaghetti with grated Parmesan."
            },
            new Recipe
            {
                Title = "Chicken Tikka Masala",
                Description = "Tender chicken in a rich, spiced tomato and cream sauce.",
                Category = "Indian",
                CookingTimeMinutes = 60,
                Difficulty = 3,
                IsFavourite = true,
                Ingredients = "600g chicken breast, cubed\n200ml natural yoghurt\n2 tsp garam masala\n1 tsp turmeric\n1 tsp cumin\n1 onion\n3 garlic cloves\n1 tin chopped tomatoes\n150ml double cream\nFresh coriander",
                Steps = "1. Marinate chicken in yoghurt, 1 tsp garam masala and turmeric for 30 min.\n2. Grill or fry chicken until charred at edges. Set aside.\n3. Fry onion and garlic until golden.\n4. Add remaining spices and cook for 1 minute.\n5. Add tomatoes and simmer 15 minutes.\n6. Stir in cream and chicken; heat through.\n7. Garnish with coriander and serve with rice or naan."
            },
            new Recipe
            {
                Title = "Avocado Toast",
                Description = "Quick and healthy breakfast — ready in under 10 minutes.",
                Category = "Breakfast",
                CookingTimeMinutes = 8,
                Difficulty = 1,
                Ingredients = "2 slices sourdough bread\n1 ripe avocado\nJuice of half a lemon\nPinch of chilli flakes\nSalt & pepper\n2 eggs (optional)",
                Steps = "1. Toast the bread until golden.\n2. Mash avocado with lemon juice, salt and pepper.\n3. Spread generously on toast.\n4. Top with chilli flakes.\n5. Optionally, top with a poached or fried egg."
            },
            new Recipe
            {
                Title = "Chocolate Lava Cake",
                Description = "Indulgent dessert with a gooey molten chocolate centre.",
                Category = "Dessert",
                CookingTimeMinutes = 25,
                Difficulty = 4,
                Ingredients = "100g dark chocolate\n100g butter\n2 eggs + 2 egg yolks\n100g caster sugar\n50g plain flour\nPinch of salt\nButter & cocoa powder for ramekins",
                Steps = "1. Preheat oven to 200°C / 180°C fan.\n2. Melt chocolate and butter together.\n3. Whisk eggs, yolks and sugar until pale.\n4. Fold chocolate into egg mixture.\n5. Sift in flour and salt; fold gently.\n6. Pour into buttered, cocoa-dusted ramekins.\n7. Bake for 12 minutes — centre should still wobble.\n8. Turn out immediately and serve with ice cream."
            },
            new Recipe
            {
                Title = "Vegetable Stir Fry",
                Description = "A quick, colourful and healthy weeknight dinner.",
                Category = "Vegetarian",
                CookingTimeMinutes = 20,
                Difficulty = 1,
                Ingredients = "1 red pepper\n1 yellow pepper\n200g tenderstem broccoli\n150g snap peas\n2 garlic cloves\n3 tbsp soy sauce\n1 tbsp sesame oil\n1 tsp ginger\nNoodles or rice to serve",
                Steps = "1. Chop all vegetables into bite-size pieces.\n2. Heat a wok over high heat until smoking.\n3. Add sesame oil, garlic and ginger; fry 30 seconds.\n4. Add harder vegetables (broccoli, pepper) first.\n5. After 3 minutes add snap peas.\n6. Splash in soy sauce and toss.\n7. Serve immediately over noodles or rice."
            }
        };

        await _db!.InsertAllAsync(samples);
    }
 

    // ── User Auth ────────────────────────────────────────────────────────────

    public async Task<RecipeVault.Models.User?> GetUserAsync(string username, string password)
    {
        await InitAsync();
        return await _db!.Table<RecipeVault.Models.User>()
                         .Where(u => u.Username == username.ToLower() && u.Password == password)
                         .FirstOrDefaultAsync();
    }

    public async Task<RecipeVault.Models.User?> GetUserByUsernameAsync(string username)
    {
        await InitAsync();
        return await _db!.Table<RecipeVault.Models.User>()
                         .Where(u => u.Username == username.ToLower())
                         .FirstOrDefaultAsync();
    }

    public async Task<int> SaveUserAsync(RecipeVault.Models.User user)
    {
        await InitAsync();
        return user.Id == 0
            ? await _db!.InsertAsync(user)
            : await _db!.UpdateAsync(user);
    }
}