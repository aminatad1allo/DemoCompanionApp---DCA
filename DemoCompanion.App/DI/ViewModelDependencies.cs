using DemoCompanion.App.ViewModel.Auth;
using DemoCompanion.App.ViewModel.Trip;
using DemoCompanion.App.ViewModel.User;
using DemoCompanion.App.ViewModel.Vehicle;
using DemoCompanion.App.ViewModel.SplashScreen;

namespace DemoCompanion.App.DI
{
    public static class ViewModelDependencies
    {
        public static IServiceCollection AddViewModels(this IServiceCollection services)
        {
            // Add the viewmodel to the service collection
            services.AddTransient<TripsViewModel>();
            services.AddTransient<VehicleViewModel>();
            services.AddTransient<AuthViewModel>();
            services.AddTransient<UserViewModel>();
            services.AddSingleton<SplashScreenViewModel>();
            return services;
        }
    }
}