using DemoCompanion.App.Pages;
using DemoCompanion.App.Pages.Splashscreens;
using DemoCompanion.App.ViewModel.Auth;
using DemoCompanionApp;

namespace DemoCompanion.App;

/// <summary>
/// Defines the shell structure for authentication and onboarding flows.
/// </summary>
public partial class LoginShell : Shell
{
	public LoginShell()
	{
		InitializeComponent();

        // Register routes for login, registration, and onboarding pages
        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("RegistrationPage", typeof(RegistrationPage));
        Routing.RegisterRoute("Onboarding1Page", typeof(Onboarding1Page));
    }

    /// <summary>
    /// Navigates to the registration page.
    /// </summary>
    public async Task NavigateToRegisterAsync()
    {
        await GoToAsync("///RegistrationPage");
    }

    /// <summary>
    /// Navigates to the login page.
    /// </summary>
    public async Task NavigateToLoginAsync()
    {
        await GoToAsync("///LoginPage");
    }

    /// <summary>
    /// Navigates to the onboarding page.
    /// </summary>
    public async Task NavigateToOnboarding1PageAsync()
    {
        await GoToAsync("///Onboarding1Page");
    }

    /// <summary>
    /// Handles the logout click event by triggering the AuthViewModel's logout.
    /// </summary>
    private void OnLogoutClicked(object sender, EventArgs e)
        {
            var authViewModel = MauiProgram.ServiceProvider.GetRequiredService<AuthViewModel>();
            _ = authViewModel.LogoutAsync();
        }

}