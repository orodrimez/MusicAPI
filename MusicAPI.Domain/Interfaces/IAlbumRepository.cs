using MusicAPI.Domain.Entities;

namespace MusicAPI.Domain.Interfaces
{
    public interface IAlbumRepository
    {
        Task<Album> GetByIdAsync(int id);
        Task<IEnumerable<Album>> GetAllAsync();
        Task AddAsync(Album album);
        Task UpdateAsync(Album album);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}
