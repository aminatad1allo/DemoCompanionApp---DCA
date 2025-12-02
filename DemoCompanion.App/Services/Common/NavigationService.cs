using DemoCompanionApp;

namespace DemoCompanion.App.Services.Common
{

    /// <summary>
    /// Provides navigation methods to move between different pages and shells in the app.
    /// </summary>
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;


        /// <summary>
        /// Initializes the NavigationService with dependency injection support.
        /// </summary>
        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Displays a simple loading page with an activity indicator.
        /// </summary>
        public async Task ShowLoadingPageAsync()
        {
            Application.Current.MainPage = new ContentPage
            {
                BackgroundColor = Color.FromArgb("#0D1F26"),
                Content = new ActivityIndicator
                {
                    IsRunning = true,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,
                    Color = Color.FromArgb("#C4EC2D")
                }
            };
        }

        /// <summary>
        /// Navigates to the trip overview page inside the main AppShell.
        /// </summary>
        public async Task NavigateToTripOverviewPageAsync()
        {
            var shell = _serviceProvider.GetRequiredService<AppShell>();
            await shell.NavigateToTripOverviewPageAsync();
            Application.Current.MainPage = shell;
        }

        /// <summary>
        /// Navigates to the register page inside the login shell.
        /// </summary>
        public async Task NavigateToRegisterPageAsync()
        {
            var shell = _serviceProvider.GetRequiredService<LoginShell>();
            await shell.NavigateToRegisterAsync();
            Application.Current.MainPage = shell;
        }

        /// <summary>
        /// Navigates to the appropriate main shell based on user role.
        /// </summary>
        public async Task NavigateToMainShellForRole(string role)
        {
            if (role == "admin")
            {
                await NavigateToRegisterPageAsync();
            }
            else
            {
                await NavigateToTripOverviewPageAsync();
            }
        }

        /// <summary>
        /// Navigates to the login shell and loads the login page.
        /// </summary>
        public async Task NavigateToLoginShell()
        {
            var shell = _serviceProvider.GetRequiredService<LoginShell>();
            await shell.NavigateToLoginAsync();
            Application.Current.MainPage = shell;
        }

        /// <summary>
        /// Navigates to the login page inside the login shell.
        /// </summary>
        public async Task NavigateToLoginPageAsync()
        {
            var shell = _serviceProvider.GetRequiredService<LoginShell>();
            await shell.NavigateToLoginAsync();
            Application.Current.MainPage = shell;
        }

        /// <summary>
        /// Navigates to the onboarding page for first-time users.
        /// </summary>
        public async Task NavigateToOnboardingPageAsync()
        {
            var shell = _serviceProvider.GetRequiredService<LoginShell>();
            await shell.NavigateToOnboarding1PageAsync();
            Application.Current.MainPage = shell;
        }

    }

}
