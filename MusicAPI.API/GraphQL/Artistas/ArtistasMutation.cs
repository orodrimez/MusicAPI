using AutoMapper;
using HotChocolate.Language;
using MusicAPI.API.GraphQL.Types;
using MusicAPI.Domain.Entities;
using MusicAPI.Domain.Interfaces;
namespace MusicAPI.API.GraphQL.Artistas;

[ExtendObjectType(OperationType.Mutation)]
public class ArtistasMutation
{
    public async Task<ArtistaPayload> CreateArtista([Service] IArtistaRepository repository, [Service] IMapper mapper, ArtistaInputType input)
    {
        var artista = mapper.Map<Artista>(input);
        await repository.AddAsync(artista);
        await repository.SaveChangesAsync();
        return mapper.Map<ArtistaPayload>(artista);
    }

    public async Task<ArtistaPayload?> UpdateArtista([Service] IArtistaRepository repository, [Service] IMapper mapper, int id, ArtistaInputType input)
    {
        var artista = await repository.GetByIdAsync(id);
        if (artista == null)
        {
            return null;
        }
        mapper.Map(input, artista);
        await repository.UpdateAsync(artista);
        await repository.SaveChangesAsync();
        return mapper.Map<ArtistaPayload>(artista);
    }

    public async Task<bool> DeleteArtista([Service] IArtistaRepository repository, int id)
    {
        var artista = await repository.GetByIdAsync(id);
        if (artista == null)
        {
            return false;
        }
        await repository.DeleteAsync(artista.Id);
        await repository.SaveChangesAsync();
        return true;
    }
}

