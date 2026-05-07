using Microsoft.EntityFrameworkCore;
using MusicAPI.Domain.Entities;
using MusicAPI.Infrastructure.Persistence;

namespace MusicAPI.API.GraphQL.Albumes;

[ExtendObjectType(OperationTypeNames.Query)]
public class AlbumesQuery
{
    //[UsePaging(DefaultPageSize = 3)]
    [UseOffsetPaging(IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Album> GetAlbums([Service] MusicDbContext context)
        => context.Albums;

    [UseFirstOrDefault]
    [UseProjection]
    public IQueryable<Album?> GetAlbum([Service] MusicDbContext context, int id)
        => context.Albums.Where(a => a.Id == id);
}