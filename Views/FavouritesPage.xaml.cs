using RecipeVault.ViewModels;

namespace RecipeVault.Views;

public partial class FavouritesPage : ContentPage
{
    public FavouritesPage(FavouritesViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}