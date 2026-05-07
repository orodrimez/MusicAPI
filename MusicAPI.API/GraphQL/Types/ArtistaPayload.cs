namespace MusicAPI.API.GraphQL.Types
{
    public class ArtistaPayload
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string? Nacionalidad { get; set; }
        public string? Instagram { get; set; }
        public string? Descripcion { get; set; }
        public int Seguidores { get; set; } 

    }
}
