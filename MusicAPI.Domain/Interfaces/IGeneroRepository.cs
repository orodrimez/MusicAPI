using MusicAPI.Domain.Entities;

namespace MusicAPI.Domain.Interfaces;
public interface IGeneroRepository
{
    Task<Genero> GetByIdAsync(int id);
    Task<IEnumerable<Genero>> GetAllAsync();
    Task DeleteByIdAsync(int id);
    Task AddAsync(Genero genero);
    Task SaveChangesAsync();
    Task UpdateAsync(Genero genero);
}

