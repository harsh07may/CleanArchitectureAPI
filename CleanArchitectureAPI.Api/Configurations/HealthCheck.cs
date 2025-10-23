using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CleanArchitectureAPI.Api.Configurations
{
    public class HealthCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            // Add any quick in-process checks here (e.g., memory thresholds) if needed.
            return Task.FromResult(HealthCheckResult.Healthy("The application is running."));
        }
    }
}
