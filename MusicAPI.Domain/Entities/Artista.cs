namespace MusicAPI.Domain.Entities;
public class Artista
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string? Nacionalidad { get; set; } = null;
    public string? Instagram { get; set; }
    public string? Descripcion { get; set; }
    public int Seguidores { get; set; } = 0;

    public ICollection<Album> Albums { get; set; }
}

