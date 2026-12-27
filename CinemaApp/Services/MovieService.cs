using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services;

public interface IMovieService
{
    Task<List<Movie>> GetByGenreAsync(Guid genreId);
    Task<List<Movie>> GetSortedAsync();
    Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, bool desc, int page, int size);
    Task<(List<Movie> Movies, int Total)> GetPageAsync(string? sort, int page, int size);
    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
    Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(Guid genreId);
    Task<Movie?> GetAsync(int id);
    Task CreateAsync(Movie movie);
    Task<bool> EditAsync(Movie input);
    Task<bool> DeleteAsync(int id);
    Task<List<Genre>> GetGenresAsync();
    Task CreateGenreAsync(Genre genre);
    Task<List<Review>> GetReviewsAsync(int movieId);
    Task AddReviewAsync(Review review);
}

public class MovieService(IMovieRepository movies, IGenericRepository<Genre> genres,
    IReviewRepository reviews, ILogger<MovieService> logger) : IMovieService
{
    private IQueryable<Movie> WithGenre => movies.Query().AsNoTracking().Include(m => m.Genre);

    public Task<List<Movie>> GetByGenreAsync(Guid genreId) => movies.GetByGenreAsync(genreId);

    public Task<List<Movie>> GetSortedAsync() =>
        WithGenre.OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name).ToListAsync();

    public Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, bool desc, int page, int size)
    {
        var query = WithGenre.Where(m => m.IsAvailable && m.GenreId == genreId);
        query = desc ? query.OrderByDescending(m => m.Name) : query.OrderBy(m => m.Name);
        var paged = query.Skip((Math.Max(page, 1) - 1) * size).Take(size);
        logger.LogInformation("SQL requête 4 :\n{Sql}", paged.ToQueryString());
        return paged.ToListAsync();
    }

    public async Task<(List<Movie> Movies, int Total)> GetPageAsync(string? sort, int page, int size)
    {
        var query = sort switch
        {
            "name_desc" => WithGenre.OrderByDescending(m => m.Name),
            "genre" => WithGenre.OrderBy(m => m.Genre!.Name),
            "genre_desc" => WithGenre.OrderByDescending(m => m.Genre!.Name),
            _ => WithGenre.OrderBy(m => m.Name)
        };
        return (await query.Skip((page - 1) * size).Take(size).ToListAsync(), await query.CountAsync());
    }

    public Task<List<MovieListItemVm>> GetMovieListAsync() =>
        movies.Query().Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable)).ToListAsync();

    public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()
    {
        var counts = await movies.Query().GroupBy(m => m.GenreId)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
        return (await genres.GetAllAsync())
            .Select(g => new GenreCountVm(g.Name, counts.GetValueOrDefault(g.Id)))
            .OrderByDescending(x => x.Count).ToList();
    }

    public Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
    {
        var query = WithGenre;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(term));
        }
        if (genreId is not null) query = query.Where(m => m.GenreId == genreId);
        if (onlyAvailable) query = query.Where(m => m.IsAvailable);
        return query.ToListAsync();
    }

    public async Task<bool> CanDeleteGenreAsync(Guid genreId) =>
        !await movies.Query().AnyAsync(m => m.GenreId == genreId);

    public Task<Movie?> GetAsync(int id) => WithGenre.SingleOrDefaultAsync(m => m.Id == id);

    public async Task CreateAsync(Movie movie)
    {
        movie.IsAvailable = true;
        await movies.AddAsync(movie);
        await movies.SaveChangesAsync();
    }

    public async Task<bool> EditAsync(Movie input)
    {
        var movie = await movies.GetByIdAsync(input.Id);
        if (movie is null) return false;
        movie.Name = input.Name;
        movie.GenreId = input.GenreId;
        await movies.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await movies.GetByIdAsync(id);
        if (movie is null) return false;
        movies.Remove(movie);
        await movies.SaveChangesAsync();
        return true;
    }

    public Task<List<Genre>> GetGenresAsync() => genres.Query().AsNoTracking().OrderBy(g => g.Name).ToListAsync();

    public async Task CreateGenreAsync(Genre genre)
    {
        await genres.AddAsync(genre);
        await genres.SaveChangesAsync();
    }

    public Task<List<Review>> GetReviewsAsync(int movieId) => reviews.GetForMovieAsync(movieId);
    public Task AddReviewAsync(Review review) => reviews.AddAsync(review);
}
