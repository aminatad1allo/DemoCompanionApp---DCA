using DemoCompanion.App.Pages;
using DemoCompanion.App.Pages.Splashscreens;
using DemoCompanionApp;

namespace DemoCompanion.App.DI
{
    public static class PageDependencies
    {
        public static IServiceCollection AddPages( this IServiceCollection services)
        {

            // Add the pages to the service collection
            services.AddSingleton<TripOverviewPage>();
            services.AddSingleton<VehiclePage>();
            services.AddSingleton<Onboarding1Page>();
            services.AddSingleton<Onboarding2Page>();
            services.AddSingleton<SplashScreenPage>();
            services.AddSingleton<LoginPage>();
            services.AddSingleton<RegistrationPage>();
            services.AddSingleton<UserPage>();
            return services;
        }
    }
}