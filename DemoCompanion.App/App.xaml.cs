using DemoCompanion.App.Pages.Splashscreens;
using DemoCompanion.App.ViewModel.SplashScreen;

namespace DemoCompanionApp
{
    /// <summary>
    /// The main entry point of the MAUI application.
    /// Sets up the initial window and starts with a splash screen.
    /// </summary>
    public partial class App : Application
    {
       private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes the App with dependency injection support.
        /// </summary>
        public App(IServiceProvider serviceProvider)
            {
                InitializeComponent();
                _serviceProvider = serviceProvider;        
        }

        /// <summary>
        /// Creates the initial window, showing the splash screen and
        /// triggering async initialization.
        /// </summary>
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Retrieve the splash screen page and its ViewMode
            var splashScreenPage = _serviceProvider.GetRequiredService<SplashScreenPage>();
            var splashViewModel = _serviceProvider.GetRequiredService<SplashScreenViewModel>();

            // Manually set the BindingContext in case it's not done via XAML
            splashScreenPage.BindingContext = splashViewModel;

            // Start the initialization process asynchronously
            _ = splashViewModel.InitializeAsync();

            return new Window(splashScreenPage);
        }
    }
    }