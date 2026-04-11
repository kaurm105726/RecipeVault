using RecipeVault.Views;

namespace RecipeVault;

/// <summary>
/// A simple Shell used only for the Login/Register flow.
/// Once logged in, App.xaml.cs switches MainPage to AppShell.
/// </summary>
public class LoginShell : Shell
{
    public LoginShell(IServiceProvider serviceProvider)
    {
        // Register the register route
        Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));

        // Set login page as the root
        var loginPage = serviceProvider.GetRequiredService<LoginPage>();
        Items.Add(new ShellContent
        {
            Content = loginPage,
            Route = "LoginPage"
        });
    }
}