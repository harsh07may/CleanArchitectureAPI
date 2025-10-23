using CleanArchitectureAPI.Api.Configurations;
using CleanArchitectureAPI.Application;
using CleanArchitectureAPI.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Serilog;

var app = CreateWebApplication(args);
await ConfigureAndRunApp(app);

WebApplication CreateWebApplication(string[] args)
{
    var builder = WebApplication.CreateBuilder(args);
    LoggingConfiguration.ConfigureSerilog(builder.Configuration);
    builder.Host.UseSerilog();

    // Register health checks once and add named checks with tags
    builder.Services
    .AddHealthChecks()
    .AddCheck<HealthCheck>("self", tags: ["liveness"]);
    //.AddCheck<ReadinessHealthCheck>("readiness-check", tags: ["readiness"]);

    // Register all other services
    builder.Services
        .AddSwaggerGen()
        .AddApplication()
        .AddInfrastructure();

    // Configure strongly typed settings objects
    builder.Services.Configure<AppSettings>(builder.Configuration.GetSection(AppSettings.SectionName));

    // Add services to the container
    builder.Services.AddControllers();
    builder.Services.AddProblemDetails();
    builder.Services.AddEndpointsApiExplorer();

    return builder.Build();
}

Task ConfigureAndRunApp(WebApplication app)
{
    var appSettings = app.Services.GetRequiredService<IOptions<AppSettings>>().Value;
    Log.Information("Starting {ApplicationName} v{Version}", appSettings.ApplicationName, appSettings.Version);

    app.UseExceptionHandler();

    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    // Health checl probe
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        Predicate = r => r.Tags.Contains("liveness"),
    });

    // TODO: Readiness probe (external dependencies)
    app.MapHealthChecks("/ready", new HealthCheckOptions
    {
        Predicate = r => r.Tags.Contains("readiness"),
    });

    return app.RunAsync();
}

// For integration testing
public partial class Program { }