using DemoCompanion.App.Services.Auth;
using DemoCompanion.App.Services.Trip;
using DemoCompanion.App.Services.User;
using DemoCompanion.App.Services.Vehicle;
using DemoCompanion.App.Services.Common;
using DemoCompanionApp.Services.Trip;
using DemoCompanion.App.Services.Common;

namespace DemoCompanion.App.DI
{

    public static class ServiceDependencies
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            // Add the services to the service collection
            services.AddSingleton<ITripService, TripService>();
            services.AddSingleton<ITripSectionBuilder, TripSectionBuilder>();
            services.AddSingleton<ITripBuilderService, TripBuilderService>();
            services.AddSingleton<IVehicleService, VehicleService>();
            services.AddSingleton<IVehicleSectionBuilder, VehicleSectionBuilder>();
            services.AddSingleton<IVehicleBuilderService, VehicleBuilderService>();
            services.AddSingleton<IAuthService, AuthService>();
            services.AddSingleton<IUserService, UserService>();
            services.AddSingleton<ISessionService, SessionService>();
            services.AddSingleton<IMainThreadService, MainThreadService>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<ILogService, LogService>();
            services.AddSingleton<IAppPreferencesService, AppPreferencesService>();
            return services;
        }
    }
}