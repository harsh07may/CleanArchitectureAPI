namespace CleanArchitectureAPI.Application.Interfaces
{
    public interface IWeatherForecastService
    {
        Task<IEnumerable<WeatherForecast>> GetAllForecastsAsync();
        Task<WeatherForecast?> GetForecastByIdAsync(Guid id);
        Task<WeatherForecast> CreateForecastAsync(WeatherForecast forecast);
        Task<WeatherForecast> UpdateForecastAsync(WeatherForecast forecast);
        Task<bool> DeleteForecastAsync(Guid id);
    }
}
