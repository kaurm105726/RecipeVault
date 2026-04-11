using RecipeVault.ViewModels;

namespace RecipeVault.Views;

public partial class MealPlannerPage : ContentPage
{
    public MealPlannerPage(MealPlannerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}