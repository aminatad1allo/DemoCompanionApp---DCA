using CommunityToolkit.Mvvm.ComponentModel;
using DemoCompanion.App.Services.Auth;
using DemoCompanion.App.Services.Common;
using DemoCompanionApp;


namespace DemoCompanion.App.ViewModel.SplashScreen
{
    /// <summary>
    /// ViewModel that handles splash screen logic and initial app navigation.
    /// </summary>
    public partial class SplashScreenViewModel : ObservableObject
    {
        private readonly ISessionService _sessionService;
        private readonly IMainThreadService _mainThreadService;
        private readonly INavigationService _navigationService;
        private readonly IAppPreferencesService _appPreferencesService;

        /// <summary>
        /// Constructor that sets up all required services.
        /// </summary>
        public SplashScreenViewModel(
            ISessionService sessionService, 
            IMainThreadService mainThreadService, 
            INavigationService navigationService,
            IAppPreferencesService appPreferencesService)
        {
            _sessionService = sessionService;
            _mainThreadService = mainThreadService;
            _navigationService = navigationService;
            _appPreferencesService = appPreferencesService;
        
        }
        private bool _initialized = false;

        /// <summary>
        /// Initializes the splash logic, loads session, and navigates accordingly.
        /// </summary>
        public async Task InitializeAsync()
        {

            // Ensure this runs only once
            if (_initialized) return;
            _initialized = true;

            // Simulate splash screen delay
            await Task.Delay(4000);

            // Load token/session data if any
            await _sessionService.LoadTokenDataAsync();

            // Navigate to onboarding if app is opened for the first time
            if (!_appPreferencesService.HasOpenedApp)
            {
                await _mainThreadService.RunOnMainThreadAsync(async () =>
                {
                    await _navigationService.NavigateToOnboardingPageAsync();
                });
                return;
            }

            // Navigate to login if user not logged in
            if (_sessionService.UserId is null)
            {
                await _mainThreadService.RunOnMainThreadAsync(async () =>
                {
                    await _navigationService.NavigateToLoginPageAsync();
                });
                return;
            }
            else
            {
                // Navigate based on user role
                if (!string.IsNullOrEmpty(_sessionService.UserRole) && _sessionService.UserRole.ToLower() == "admin")
                {
                    await _mainThreadService.RunOnMainThreadAsync(async () =>
                    {
                        await _navigationService.NavigateToRegisterPageAsync();
                    });
                }
                else
                {
                    await _mainThreadService.RunOnMainThreadAsync(async () =>
                    {
                        await _navigationService.NavigateToTripOverviewPageAsync();
                    });
                }
            }
        }
    }

}
