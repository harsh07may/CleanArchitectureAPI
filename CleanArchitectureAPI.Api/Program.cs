using CleanArchitectureAPI.Api.Configurations;
using CleanArchitectureAPI.Application;
using CleanArchitectureAPI.Infrastructure;
using Microsoft.Extensions.Options;
using Serilog;

var app = CreateWebApplication(args);
await ConfigureAndRunApp(app);

WebApplication CreateWebApplication(string[] args)
{
    var builder = WebApplication.CreateBuilder(args);
    LoggingConfiguration.ConfigureSerilog(builder.Configuration);
    builder.Host.UseSerilog();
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

    return app.RunAsync();
}

// For integration testing
public partial class Program { }