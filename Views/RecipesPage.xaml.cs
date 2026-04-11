using RecipeVault.ViewModels;

namespace RecipeVault.Views;

public partial class RecipesPage : ContentPage
{
    // ViewModel is injected via DI and set as BindingContext
    public RecipesPage(RecipesViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}