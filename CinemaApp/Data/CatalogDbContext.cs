using Microsoft.EntityFrameworkCore;
using CinemaApp.Models;
using System.Text.Json;

namespace CinemaApp.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(
        DbContextOptions<CatalogDbContext> options)
        : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>()
            .HasOne(movie => movie.Genre)
            .WithMany(genre => genre.Movies)
            .HasForeignKey(movie => movie.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
        if (!File.Exists(seedPath))
        {
            throw new FileNotFoundException("Le fichier de seed des genres est introuvable.", seedPath);
        }

        var genres = JsonSerializer.Deserialize<List<Genre>>(
            File.ReadAllText(seedPath),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("Le fichier de seed des genres est vide ou invalide.");

        modelBuilder.Entity<Genre>().HasData(genres.Select(g => new Genre { Id = g.Id, Name = g.Name }));
        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "Inception", GenreId = Guid.Parse("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c"), IsAvailable = true },
            new Movie { Id = 2, Name = "Gladiator", GenreId = Guid.Parse("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285"), IsAvailable = true },
            new Movie { Id = 3, Name = "Interstellar", GenreId = Guid.Parse("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c"), IsAvailable = true });
    }
}
