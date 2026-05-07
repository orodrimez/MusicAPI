using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MusicAPI.Domain.Entities;

namespace MusicAPI.Infrastructure.Persistence;

public static class SeedData
{
    public static async Task SeedAsync(MusicDbContext context, ILogger logger)
    {
        try
        {

            if (await context.Albums.AnyAsync())
            {
                return;
            }

            logger.LogInformation("Iniciando proceso de seed...");

            var artistas = new List<Artista>
            {
                new Artista
                {
                    Nombre = "Daft Punk",
                    Nacionalidad = "Francia",
                    Seguidores = 1000000,
                    Instagram = "@daftpunk"
                },
                new Artista
                {
                    Nombre = "Coldplay",
                    Nacionalidad = "UK",
                    Seguidores = 2000000,
                    Instagram = "@coldplay"
                }
            };

            await context.Artistas.AddRangeAsync(artistas);
            await context.SaveChangesAsync();

            var generos = new List<Genero>
            {
                new Genero { Nombre = "Electrónica" },
                new Genero { Nombre = "Rock Alternativo" }
            };

            await context.Generos.AddRangeAsync(generos);
            await context.SaveChangesAsync();

            var albums = new List<Album>
            {
                new Album
                {
                    Titulo = "Random Access Memories",
                    Portada = "ram.jpg",
                    AnoLanzamiento = 2013,
                    clasificacion = Clasificacion.General,
                    ArtistaId = artistas[0].Id,
                    GeneroId = generos[0].Id
                },
                new Album
                {
                    Titulo = "A Rush of Blood to the Head",
                    Portada = "rush.jpg",
                    AnoLanzamiento = 2002,
                    clasificacion = Clasificacion.MayoresDe7,
                    ArtistaId = artistas[1].Id,
                    GeneroId = generos[1].Id
                }
            };

            await context.Albums.AddRangeAsync(albums);
            await context.SaveChangesAsync();

            logger.LogInformation("Seed completado correctamente.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error durante el proceso de seed.");
            throw;
        }
    }
}