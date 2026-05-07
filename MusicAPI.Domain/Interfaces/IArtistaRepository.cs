using MusicAPI.Domain.Entities;

namespace MusicAPI.Domain.Interfaces;
public interface IArtistaRepository
{
    Task<Artista> GetByIdAsync(int id);
    Task<IEnumerable<Artista>> GetAllAsync();
    Task AddAsync(Artista artista);
    Task DeleteAsync(int id);
    Task SaveChangesAsync();

    Task UpdateAsync(Artista artista);
}

