using AutoMapper;
using HotChocolate.Language;
using MusicAPI.API.GraphQL.Types;
using MusicAPI.Domain.Entities;
using MusicAPI.Domain.Interfaces;
using MusicAPI.Infrastructure.Persistence;

namespace MusicAPI.API.GraphQL.Albumes;

[ExtendObjectType(OperationType.Mutation)]
public class AlbumesMutation
{
    public async Task<AlbumPayload> CreateAlbum(
        [Service] IAlbumRepository albumRepository,
        [Service] IMapper mapper,
        AlbumInputType inputAlbum)
    {
        var album = mapper.Map<Album>(inputAlbum);

        await albumRepository.AddAsync(album);
        await albumRepository.SaveChangesAsync();

        return mapper.Map<AlbumPayload>(album);
    }

    public async Task<AlbumPayload> UpdateAlbum(
        [Service] IAlbumRepository albumRepository,
        [Service] IMapper mapper,
        int id,
        AlbumInputType inputAlbum)
    {
        var album = mapper.Map <Album>(inputAlbum);
        album.Id = id;

        await albumRepository.UpdateAsync(album);
        await albumRepository.SaveChangesAsync();

        return  mapper.Map<AlbumPayload>(album);
    }

    public async Task<bool> DeleteAlbum( 
        [Service] IAlbumRepository albumRepository, 
        int id)
    {

        var album = await albumRepository.GetByIdAsync(id);
        if (album == null)
        {
            return false;
        }
        await albumRepository.DeleteAsync(album.Id);
        await albumRepository.SaveChangesAsync();
        return true;
    }
}

