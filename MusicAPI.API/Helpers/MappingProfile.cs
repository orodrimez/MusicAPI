using AutoMapper;
using MusicAPI.API.GraphQL.Types;
using MusicAPI.Domain.Entities;

namespace MusicAPI.API.Helpers;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Album, AlbumInputType>()
            .ReverseMap()
            .ForMember(u=> u.artista, alInput => alInput.Ignore())
            .ForMember(u => u.genero, alInput => alInput.Ignore());

        CreateMap<Album, AlbumPayload>()
            .ReverseMap()
            .ForMember(u => u.artista, alInput => alInput.Ignore())
            .ForMember(u => u.genero, alInput => alInput.Ignore());
        
        CreateMap<Artista, ArtistaInputType>()
            .ReverseMap();
        
        CreateMap<Artista, ArtistaPayload>()
            .ReverseMap();

        CreateMap<Genero, GeneroInputType>()
            .ReverseMap();

        CreateMap <Genero, GeneroPayload>()
            .ReverseMap();
    }
}

