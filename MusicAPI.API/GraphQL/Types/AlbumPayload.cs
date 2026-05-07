using MusicAPI.Domain.Entities;

namespace MusicAPI.API.GraphQL.Types;
public class AlbumPayload
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Portada { get; set; }
    public Clasificacion clasificacion { get; set; }
    public int GeneroId { get; set; }
    public int ArtistaId { get; set; }
    public int AnoLanzamiento { get; set; }
}

