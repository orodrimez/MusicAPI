using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusicAPI.Infrastructure.Persistence.Configurations
{
    internal class GeneroConfiguration : IEntityTypeConfiguration<Genero>
    {
        public void Configure(EntityTypeBuilder<Genero> builder)
        {
            builder.ToTable("Genero", "music");

            builder.HasKey(a=> a.Id);

            builder.Property(g => g.Id)
                .ValueGeneratedOnAdd();

            builder.Property(g => g.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(g => g.Albums)
                .WithOne(a => a.genero)
                .HasForeignKey(a => a.GeneroId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
