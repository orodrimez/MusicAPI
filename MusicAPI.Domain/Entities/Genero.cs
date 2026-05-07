namespace MusicAPI.Domain.Entities;
public class Genero
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public ICollection<Album> Albums { get; set; } = new List<Album>(); 
}
