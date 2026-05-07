using Microsoft.EntityFrameworkCore;
using MusicAPI.Domain.Entities;
using MusicAPI.Domain.Interfaces;
using MusicAPI.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusicAPI.Infrastructure.Repositories
{
    public class GeneroRepository : IGeneroRepository
    {
        private readonly MusicDbContext _context;

        public GeneroRepository(MusicDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Genero genero)
        {
            await _context.Generos.AddAsync(genero);
        }

        public async Task DeleteByIdAsync(int id)
        {
            await _context.Generos.Where(g => g.Id == id).ExecuteDeleteAsync(); 
        }

        public async Task<IEnumerable<Genero>> GetAllAsync()
        {
            return await _context.Generos.ToListAsync();
        }

        public async Task<Genero> GetByIdAsync(int id)
        {
            return await _context.Generos.FindAsync(id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Genero genero)
        {
            _context.Generos.Update(genero);
            await _context.SaveChangesAsync();
        }
    }
}
