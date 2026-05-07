using Microsoft.EntityFrameworkCore;
using MusicAPI.Domain.Entities;
using MusicAPI.Domain.Interfaces;
using MusicAPI.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusicAPI.Infrastructure.Repositories
{
    public class ArtistaRepository : IArtistaRepository
    {
        private readonly MusicDbContext _context;

        public ArtistaRepository(MusicDbContext context)
        {
            _context = context; 
        }

        public async Task AddAsync(Artista artista)
        {
            await _context.Artistas.AddAsync(artista);
        }

        public async Task DeleteAsync(int id)
        {
            await _context.Artistas.Where(a => a.Id == id).ExecuteDeleteAsync();
        }

        public async Task<IEnumerable<Artista>> GetAllAsync()
        {
            return await _context .Artistas.ToListAsync();
        }

        public async Task<Artista> GetByIdAsync(int id)
        {
            return await _context.Artistas.FindAsync(id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Artista artista)
        {
            _context.Artistas.Update(artista);
            await _context.SaveChangesAsync();
        }

    }
}
