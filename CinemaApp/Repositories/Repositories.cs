using System.Linq.Expressions;
using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Repositories;

public interface IGenericRepository<T> where T : class
{
    IQueryable<T> Query();
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(object id);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task SaveChangesAsync();
}

public class GenericRepository<T>(DbContext db) : IGenericRepository<T> where T : class
{
    protected DbSet<T> Set => db.Set<T>();
    public IQueryable<T> Query() => Set;
    public Task<List<T>> GetAllAsync() => Set.AsNoTracking().ToListAsync();
    public async Task<T?> GetByIdAsync(object id) => await Set.FindAsync(id);
    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) => Set.Where(predicate).ToListAsync();
    public async Task AddAsync(T entity) => await Set.AddAsync(entity);
    public void Update(T entity) => Set.Update(entity);
    public void Remove(T entity) => Set.Remove(entity);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public class CatalogRepository<T>(CatalogDbContext db) : GenericRepository<T>(db) where T : class;
public class RentalRepository<T>(RentalDbContext db) : GenericRepository<T>(db) where T : class;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<List<Movie>> GetByGenreAsync(Guid genreId);
    Task<List<Movie>> GetAvailableAsync();
}

public class MovieRepository(CatalogDbContext db) : CatalogRepository<Movie>(db), IMovieRepository
{
    public Task<List<Movie>> GetByGenreAsync(Guid genreId) =>
        Set.Include(m => m.Genre).Where(m => m.GenreId == genreId).ToListAsync();
    public Task<List<Movie>> GetAvailableAsync() =>
        Set.Include(m => m.Genre).Where(m => m.IsAvailable).ToListAsync();
}
