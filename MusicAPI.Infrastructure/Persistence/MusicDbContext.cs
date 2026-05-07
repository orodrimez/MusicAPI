using Microsoft.EntityFrameworkCore;
using MusicAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace MusicAPI.Infrastructure.Persistence;
public class MusicDbContext : DbContext
{

    public MusicDbContext(DbContextOptions<MusicDbContext> options)
    : base(options)
    {
    }

    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Artista> Artistas => Set<Artista>();
    public DbSet<Genero> Generos => Set<Genero>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {    
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

}

