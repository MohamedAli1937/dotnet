using CinemaApp.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CinemaApp.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetForMovieAsync(int movieId);
    Task AddAsync(Review review);
}

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IOptions<MongoDbSettings> options)
    {
        var settings = MongoClientSettings.FromConnectionString(options.Value.ConnectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(2);
        _reviews = new MongoClient(settings).GetDatabase(options.Value.DatabaseName).GetCollection<Review>("reviews");
    }

    public Task<List<Review>> GetForMovieAsync(int movieId) =>
        _reviews.Find(r => r.MovieId == movieId).SortByDescending(r => r.CreatedAt).ToListAsync();
    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);
}
