namespace MusicAPI.Domain.Entities;
public class Album
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Portada { get; set; }
    public Clasificacion clasificacion { get; set; }
    public int GeneroId { get; set; }
    public Genero genero { get; set; } = null!;
    public int ArtistaId { get; set; }
    public Artista artista { get; set; } = null!;
    public int AnoLanzamiento { get; set; }
}
