using DemoCompanion.Api.Repositories.Authentication;
using DemoCompanion.Api.Repositories.Trip;
using DemoCompanion.Api.Repositories.User;
using DemoCompanion.Api.Repositories.Vehicle;
using DemoCompanion.Api.Repositories.WebHostToken;

namespace DemoCompanion.Api.Repositories
{
    public static class RepositoryDependencies
    {
        public static IServiceCollection AddDatabaseRepositories(this IServiceCollection services)
        {
            // Add the database repositories to the service collection
            services.AddScoped<IDatabaseTripRepository, DatabaseTripRepository>();
            services.AddScoped<IDatabaseVehicleRepository, DatabaseVehicleRepository>();
            services.AddScoped<IDatabaseUserRepository, DatabaseUserRepository>();
            services.AddScoped<IDatabaseAuthRepository, DatabaseAuthRepository>();
            services.AddScoped<IDatabaseWebHostTokenRepository, DatabaseWebHostTokenRepository>();
            return services;
        }
    }
}