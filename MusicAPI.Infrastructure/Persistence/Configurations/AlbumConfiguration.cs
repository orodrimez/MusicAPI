using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MusicAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MusicAPI.Infrastructure.Persistence.Configurations
{
    internal class AlbumConfiguration : IEntityTypeConfiguration<Album>
    {
        public void Configure(EntityTypeBuilder<Album> builder)
        {
            builder.ToTable("Album", "music");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.Titulo)
                .IsRequired()
                .HasMaxLength(200);
            
            builder.Property(a=>a.Portada)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(a=>a.clasificacion)
                .HasDefaultValue(Clasificacion.General);



        }
    }
}
