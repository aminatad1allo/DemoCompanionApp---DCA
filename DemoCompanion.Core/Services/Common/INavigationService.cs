
namespace DemoCompanion.App.Services.Common

{
    /// <summary>
    /// Provides navigation methods to move between different pages or shells in the app.
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Navigates to the main shell based on the user's role (e.g., admin or sales).
        /// </summary>
        /// <param name="role">The user role determining which shell to open.</param>
        Task NavigateToMainShellForRole(string role);

        /// <summary>
        /// Navigates to the login shell.
        /// </summary>
        Task NavigateToLoginShell();

        /// <summary>
        /// Navigates to the register page.
        /// </summary>
        Task NavigateToRegisterPageAsync();

        /// <summary>
        /// Navigates to the trip overview page.
        /// </summary>
        Task NavigateToTripOverviewPageAsync();

        /// <summary>
        /// Displays a loading page.
        /// </summary>
        Task ShowLoadingPageAsync();

        /// <summary>
        /// Navigates to the login page (not shell).
        /// </summary>
        Task NavigateToLoginPageAsync();

        /// <summary>
        /// Navigates to the onboarding page for first-time users.
        /// </summary>
        Task NavigateToOnboardingPageAsync();

    }

}
