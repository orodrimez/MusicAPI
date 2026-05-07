namespace MusicAPI.API.GraphQL.Types;
public class ArtistaInputType
{
    public string Nombre { get; set; }
    public string? Nacionalidad { get; set; } = null;
    public string? Instagram { get; set; }
    public string? Descripcion { get; set; }
    public int Seguidores { get; set; } = 0;

}

