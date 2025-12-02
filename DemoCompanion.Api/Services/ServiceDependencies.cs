using DemoCompanion.Api.Services.Authentication;
using DemoCompanion.Api.Services.Email;
using DemoCompanion.Api.Services.Trip;
using DemoCompanion.Api.Services.User;
using DemoCompanion.Api.Services.Vehicle;
using DemoCompanion.Api.Services.WebHostToken;

namespace DemoCompanion.Api.Services
{
    public static class ServiceDependencies
    {

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Add the API Services to the service collection
            services.AddScoped<ITripService, TripService>();
            services.AddScoped<IVehicleService, VehicleService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IEmailService, SmtpEmailService>();
            services.AddScoped<IWebHostTokenService, WebHostTokenService>();
            return services;
        }
    }
}