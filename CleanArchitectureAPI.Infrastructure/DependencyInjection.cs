using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureAPI.Infrastructure
{
    // TODO:
    // Create a IApplicationDbContext within Application/Interfaces, register it Infrastructure/DependencyInjection.cs. 
    // With this we get rid of the unneccessary IRepository<T> abstraction and use EF Core directly
    // within the Service layer.
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IWeatherForecastRepository, IWeatherForecastRepository>();
            return services;
        }
    }
}
