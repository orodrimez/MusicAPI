using MusicAPI.Domain.Entities;
using MusicAPI.Infrastructure.Persistence;

namespace MusicAPI.API.GraphQL.Generos;

[ExtendObjectType(OperationTypeNames.Query)]
public class GenerosQuery
{
    //[UsePaging(DefaultPageSize = 3)]
    [UseOffsetPaging(IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Genero> GetGeneros([Service] MusicDbContext context)
        => context.Generos;

    [UseFirstOrDefault]
    [UseProjection]
    public IQueryable<Genero?> GetGenero([Service] MusicDbContext context, int id)
        => context.Generos.Where(g => g.Id == id);
}

