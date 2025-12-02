using DemoCompanion.App.ViewModel.Auth;

namespace DemoCompanion.App.Pages;

/// <summary>
/// Represents the login page which binds to the AuthViewModel.
/// </summary>
public partial class LoginPage : ContentPage
{
    /// <summary>
    /// Initializes the LoginPage and sets up data binding to the AuthViewModel.
    /// </summary>
    public LoginPage(AuthViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

    /// <summary>
    /// Called when the page appears. Disables the flyout menu for the login screen.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);
    }
}