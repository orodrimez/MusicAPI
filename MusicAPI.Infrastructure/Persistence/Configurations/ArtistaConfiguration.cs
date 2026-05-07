

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicAPI.Domain.Entities;

namespace MusicAPI.Infrastructure.Persistence.Configurations;

internal class ArtistaConfiguration : IEntityTypeConfiguration<Artista>
{
    public void Configure(EntityTypeBuilder<Artista> builder)
    {
        builder.ToTable("Artista", "music");

        builder.HasKey(a => a.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(a => a.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(a => a.Albums)
            .WithOne(a => a.artista)
            .HasForeignKey(a => a.ArtistaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

