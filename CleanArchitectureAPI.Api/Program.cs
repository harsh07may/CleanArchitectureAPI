using CleanArchitectureAPI.Application;
using CleanArchitectureAPI.Infrastructure;

var app = CreateWebApplication(args);
await ConfigureAndRunApp(app);

WebApplication CreateWebApplication(string[] args)
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services
        .AddSwaggerGen()
        .AddApplication()
        .AddInfrastructure();

    // Add services to the container
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();

    return builder.Build();
}

Task ConfigureAndRunApp(WebApplication app)
{
    // Configure the HTTP request pipeline
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    app.UseStatusCodePages();
    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    return app.RunAsync();
}

// For integration testing
public partial class Program { }