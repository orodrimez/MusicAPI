using MusicAPI.Domain.Entities;
using MusicAPI.Infrastructure.Persistence;

namespace MusicAPI.API.GraphQL.Artistas;

[ExtendObjectType(OperationTypeNames.Query)]
public class ArtistasQuery 
{
    [UseOffsetPaging(IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Artista> GetArtistas([Service] MusicDbContext context)
        => context.Artistas;

    [UseFirstOrDefault]
    [UseProjection]
    public IQueryable<Artista?> GetArtista([Service] MusicDbContext context, int id)
        => context.Artistas.Where(a => a.Id == id);
}

