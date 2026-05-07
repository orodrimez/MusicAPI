using Microsoft.EntityFrameworkCore;
using MusicAPI.API.Extensions;
using MusicAPI.API.GraphQL.Albumes;
using MusicAPI.API.GraphQL.Artistas;
using MusicAPI.API.GraphQL.Generos;
using MusicAPI.Domain.Interfaces;
using MusicAPI.Infrastructure.Persistence;
using MusicAPI.Infrastructure.Repositories;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddAutoMapper(Assembly.GetEntryAssembly());

builder.Services
    .AddGraphQLServer()
    .AddQueryType()
    .AddMutationType()
    .AddAPITypes()
    .AddProjections()
    .AddFiltering()
    .AddSorting();


// Configure the HTTP request pipeline.

builder.Services.AddDbContext<MusicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAlbumRepository, AlbumRepository>();
builder.Services.AddScoped<IArtistaRepository, ArtistaRepository>();
builder.Services.AddScoped<IGeneroRepository, GeneroRepository>();

var app = builder.Build();

await app.ConfigurarMigraciones();

app.MapGraphQL();
app.UseHttpsRedirection();
app.Run();
