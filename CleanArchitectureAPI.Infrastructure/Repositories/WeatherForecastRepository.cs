namespace CleanArchitectureAPI.Infrastructure.Repositories
{
    public class WeatherForecastRepository : IWeatherForecastRepository
    {
        private static readonly List<WeatherForecast > _forecasts = [];

        public Task<IEnumerable<WeatherForecast>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<WeatherForecast>>(_forecasts);
        }

        public Task<WeatherForecast?> GetByIdAsync(Guid id)
        {
            var forecast = _forecasts.FirstOrDefault(f => f.Id == id);
            return Task.FromResult(forecast);
        }

        public Task<WeatherForecast> CreateAsync(WeatherForecast forecast)
        {
            forecast.UpdatedAt = DateTime.Now;
            _forecasts.Add(forecast);
            return Task.FromResult(forecast);
        }

        public Task<WeatherForecast> UpdateAsync(WeatherForecast forecast)
        {
            var existing = _forecasts.FirstOrDefault(f => f.Id == forecast.Id);
            if (existing != null)
            {
                forecast.UpdatedAt = DateTime.Now;
                _forecasts.Remove(existing);
                _forecasts.Add(forecast);

            }
            return Task.FromResult(forecast);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            var forecast = _forecasts.FirstOrDefault(f => f.Id == id);
            if (forecast != null)
            {
                _forecasts.Remove(forecast);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
