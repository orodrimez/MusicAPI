using Microsoft.EntityFrameworkCore;
using MusicAPI.Infrastructure.Persistence;

namespace MusicAPI.API.Extensions;

public static class MigrationExtensions
{
    public static async Task ConfigurarMigraciones(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();

        try
        {
            var context = services.GetRequiredService<MusicDbContext>();
            var logger = loggerFactory.CreateLogger<Program>();
            await context.Database.MigrateAsync();
            await SeedData.SeedAsync(context, logger);
        }
        catch (Exception ex)
        {
            var logger = loggerFactory.CreateLogger<Program>();
            logger.LogError(ex, "Ocurrió un error durante la migración");
        }
    }
}