using Microsoft.Extensions.DependencyInjection;
namespace CleanArchitectureAPI.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IWeatherForecastService, WeatherForecastService>();
            return services;
        }
    }
}
