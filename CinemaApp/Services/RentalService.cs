using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services;

public interface IRentalService
{
    Task<string?> RentAsync(int movieId, int customerId);
    Task<List<RentalVm>> GetRentalHistoryAsync(int customerId);
    Task<List<RentalVm>> GetLastRentalsAsync(int customerId, int n);
    Task<RentalVm?> GetOwnedAsync(int rentalId, int customerId);
    Task<List<MovieRentalCountVm>> GetMostRentedMoviesAsync(int top);
    Task<List<Movie>> GetNeverRentedMoviesAsync();
    Task<double> GetAverageRentalsPerCustomerAsync();
}

public class RentalService(IMovieRepository movies, IGenericRepository<Rental> rentals,
    IGenericRepository<Customer> customers) : IRentalService
{
    // Retourne null en cas de succès, sinon le message d'erreur
    public async Task<string?> RentAsync(int movieId, int customerId)
    {
        var movie = await movies.GetByIdAsync(movieId);
        if (movie is null) return "Film introuvable.";
        if (!movie.IsAvailable) return "Ce film n'est pas disponible.";

        movie.IsAvailable = false;
        try { await movies.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return "Ce film vient d'être loué par un autre client."; }

        try
        {
            await rentals.AddAsync(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
            await rentals.SaveChangesAsync();
            return null;
        }
        catch (DbUpdateException)
        {
            movie.IsAvailable = true; // compensation
            await movies.SaveChangesAsync();
            return "La location a échoué, veuillez réessayer.";
        }
    }

    private IQueryable<Rental> Of(int customerId) =>
        rentals.Query().AsNoTracking().Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt);

    // Deux requêtes (une par base), sans N+1
    private async Task<List<RentalVm>> WithTitlesAsync(List<Rental> list)
    {
        var ids = list.Select(r => r.MovieId).Distinct().ToList();
        var titles = await movies.Query().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => m.Name);
        return list.Select(r => new RentalVm(r.Id, titles.GetValueOrDefault(r.MovieId, "Film supprimé"), r.RentedAt)).ToList();
    }

    public async Task<List<RentalVm>> GetRentalHistoryAsync(int customerId) =>
        await WithTitlesAsync(await Of(customerId).ToListAsync());

    public async Task<List<RentalVm>> GetLastRentalsAsync(int customerId, int n) =>
        await WithTitlesAsync(await Of(customerId).Take(n).ToListAsync());

    public async Task<RentalVm?> GetOwnedAsync(int rentalId, int customerId)
    {
        var list = await Of(customerId).Where(r => r.Id == rentalId).ToListAsync();
        return (await WithTitlesAsync(list)).SingleOrDefault();
    }

    public async Task<List<MovieRentalCountVm>> GetMostRentedMoviesAsync(int top)
    {
        var stats = await rentals.Query().GroupBy(r => r.MovieId)
            .Select(g => new { g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).Take(top).ToListAsync();
        var ids = stats.Select(x => x.Key).ToList();
        var titles = await movies.Query().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => m.Name);
        return stats.Select(x => new MovieRentalCountVm(titles.GetValueOrDefault(x.Key, "Film supprimé"), x.Count)).ToList();
    }

    public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        var ids = await rentals.Query().Select(r => r.MovieId).Distinct().ToListAsync();
        return await movies.Query().Where(m => !ids.Contains(m.Id)).ToListAsync();
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        var counts = await customers.Query().Select(c => c.Rentals.Count()).ToListAsync();
        return counts.Count == 0 ? 0 : counts.Average();
    }
}
