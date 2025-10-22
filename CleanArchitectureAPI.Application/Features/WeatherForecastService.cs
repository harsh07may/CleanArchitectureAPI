namespace CleanArchitectureAPI.Application.Features
{
    public class WeatherForecastService : IWeatherForecastService
    {
        // TODO:
        // Create a IApplicationDbContext within Application/Interfaces, register it Infrastructure/DependencyInjection.cs. 
        // With this we get rid of the unneccessary IRepository<T> abstraction and use EF Core directly
        // within the Service layer.
        private readonly IWeatherForecastRepository _repository;

        public WeatherForecastService(IWeatherForecastRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<WeatherForecast>> GetAllForecastsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<WeatherForecast?> GetForecastByIdAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<WeatherForecast> CreateForecastAsync(WeatherForecast forecast)
        {
            forecast.Id = Guid.NewGuid();
            return await _repository.CreateAsync(forecast);
        }

        public async Task<WeatherForecast> UpdateForecastAsync(WeatherForecast forecast)
        {
            return await _repository.UpdateAsync(forecast);
        }

        public async Task<bool> DeleteForecastAsync(Guid id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
