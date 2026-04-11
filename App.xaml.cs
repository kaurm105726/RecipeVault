using RecipeVault.Views;

namespace RecipeVault;

public partial class App : Application
{
    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();

        var loggedInUser = Preferences.Get("LoggedInUser", string.Empty);

        if (!string.IsNullOrEmpty(loggedInUser))
        {
            MainPage = new AppShell();
        }
        else
        {
            MainPage = new LoginShell(serviceProvider);
        }
    }
}