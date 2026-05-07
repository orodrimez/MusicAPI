using AutoMapper;
using HotChocolate.Language;
using MusicAPI.API.GraphQL.Types;
using MusicAPI.Domain.Entities;
using MusicAPI.Domain.Interfaces;

namespace MusicAPI.API.GraphQL.Generos;
[ExtendObjectType(OperationType.Mutation)]
public class GenerosMutation
{
    public async Task<GeneroPayload> CreateGenero([Service] IGeneroRepository repository, [Service] IMapper mapper, GeneroInputType input)
    {
        var genero = mapper.Map<Genero>(input);
        await repository.AddAsync(genero);
        await repository.SaveChangesAsync();
        return mapper.Map<GeneroPayload>(genero);
    }

    public async Task<GeneroPayload?> UpdateGenero([Service] IGeneroRepository repository, [Service] IMapper mapper, int id, GeneroInputType input)
    {
        var genero = await repository.GetByIdAsync(id);
        if (genero == null)
        {
            return null;
        }
        mapper.Map(input, genero);
        await repository.UpdateAsync(genero);
        await repository.SaveChangesAsync();
        return mapper.Map<GeneroPayload>(genero);
    }

    public async Task<bool> DeleteGenero([Service] IGeneroRepository repository, int id)
    {
        var genero = await repository.GetByIdAsync(id);
        if (genero == null)
        {
            return false;
        }
        await repository.DeleteByIdAsync(genero.Id);
        await repository.SaveChangesAsync();
        return true;
    }
}

