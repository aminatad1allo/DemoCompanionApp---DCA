using DemoCompanion.App.ViewModel.Auth;

namespace DemoCompanionApp
{
    /// <summary>
    /// Defines the main app shell structure for logged-in users.
    /// Handles routing and global navigation.
    /// </summary>
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register route for the trip overview page
            Routing.RegisterRoute("TripOverviewPage", typeof(TripOverviewPage));

        }

        /// <summary>
        /// Navigates to the trip overview page.
        /// </summary>
        public async Task NavigateToTripOverviewPageAsync()
        {
            await GoToAsync("//TripOverviewPage");
        }

        /// <summary>
        /// Handles logout by calling the AuthViewModel's logout logic.
        /// </summary>
        private void OnLogoutClicked(object sender, EventArgs e)
        {
            var authViewModel = MauiProgram.ServiceProvider.GetRequiredService<AuthViewModel>();
            _ = authViewModel.LogoutAsync();
        }
    }
}
