using RecipeVault.Views;

namespace RecipeVault;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for pages that are NOT in the TabBar (detail pages).
        // This allows Shell.Current.GoToAsync(nameof(RecipeDetailPage)) to work
        // from any ViewModel without a direct page reference (decoupling).
        Routing.RegisterRoute(nameof(RecipeDetailPage), typeof(RecipeDetailPage));
    }
}