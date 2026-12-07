
using Game.Api.Services;
using Game.Domain;
using Microsoft.EntityFrameworkCore;

namespace Game.Features;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        ConfigureServices(builder);

        var app = builder.Build();

        Configure(app);

        app.Run();
    }

    // Services en database registreren
    private static void ConfigureServices(WebApplicationBuilder builder)
    {
        // Databaseverbinding ophalen uit User Secrets
        var connectionString = builder.Configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Databaseverbinding is niet ingesteld."
            );

        // Week 4: MySQL verbinden met Entity Framework Core
        builder.Services.AddDbContext<GameDbContext>(options =>
        {
            options.UseLazyLoadingProxies();

            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            );
        });

        // Controllers registreren
        builder.Services.AddControllers();

        // GameService registreren
        builder.Services.AddScoped<GameService>();
    }

    // API-routes instellen
    private static void Configure(WebApplication app)
    {
        app.MapControllers();

        // Status controleren
        app.MapGet("/api/status", () => new
        {
            message = "API werkt"
        });
    }
}
