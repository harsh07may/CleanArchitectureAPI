using CleanArchitectureAPI.Api.Configurations;
using CleanArchitectureAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CleanArchitectureAPI.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherForecastService _service;
        private readonly ILogger<WeatherForecastController> _logger;
        private readonly AppSettings _appSettings;

        public WeatherForecastController(IOptions<AppSettings> appSettings, IWeatherForecastService service, ILogger<WeatherForecastController> logger)
        {
            _appSettings = appSettings.Value;
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WeatherForecast>>> GetAll()
        {
            _logger.LogInformation("Fetching all weather forecasts on {ApplicationName}", _appSettings.ApplicationName);
            var forecasts = await _service.GetAllForecastsAsync();
            return Ok(forecasts);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<WeatherForecast>> GetById(Guid id)
        {
            var forecast = await _service.GetForecastByIdAsync(id);
            if (forecast == null)
                return NotFound();

            return Ok(forecast);
        }

        [HttpPost]
        public async Task<ActionResult<WeatherForecast>> Create(WeatherForecast forecast)
        {
            var created = await _service.CreateForecastAsync(forecast);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<WeatherForecast>> Update(Guid id, WeatherForecast forecast)
        {
            forecast.Id = id;
            var updated = await _service.UpdateForecastAsync(forecast);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteForecastAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
