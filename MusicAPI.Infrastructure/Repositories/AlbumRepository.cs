using Microsoft.EntityFrameworkCore;
using MusicAPI.Domain.Entities;
using MusicAPI.Domain.Interfaces;
using MusicAPI.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusicAPI.Infrastructure.Repositories
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly MusicDbContext _context;

        public AlbumRepository(MusicDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Album album)
        {
            await _context.Albums.AddAsync(album);
        }

        public async Task DeleteAsync(int id)
        {
            await _context.Albums.Where(a => a.Id == id).ExecuteDeleteAsync();
        }

        public async Task<IEnumerable<Album>> GetAllAsync()
        {
             return await _context.Albums.ToListAsync();
        }

        public async Task<Album> GetByIdAsync(int id)
        {
            return await _context.Albums.FindAsync(id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Album album)
        {
            await _context.Albums.Where(a => a.Id == album.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.Titulo, album.Titulo)
                    .SetProperty(a => a.Portada, album.Portada)
                    .SetProperty(a => a.AnoLanzamiento, album.AnoLanzamiento)
                    .SetProperty(a => a.clasificacion, album.clasificacion)
                    .SetProperty(a => a.ArtistaId, album.ArtistaId)
                    .SetProperty(a => a.GeneroId, album.GeneroId));
        }
        
    }
}
