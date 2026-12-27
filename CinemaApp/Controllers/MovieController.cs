using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MongoDB.Driver;

namespace CinemaApp.Controllers;

[Authorize(Roles = "Admin")]
public class MovieController(IMovieService movies) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var (list, total) = await movies.GetPageAsync(sortOrder, page, pageSize);
        ViewBag.SortOrder = sortOrder;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        return View(list);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var movie = await movies.GetAsync(id);
        if (movie is null) return NotFound();
        var reviews = new List<Review>();
        try { reviews = await movies.GetReviewsAsync(id); }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            ViewBag.ReviewsUnavailable = "Les avis sont indisponibles.";
        }
        return View(new MovieDetailsViewModel
        {
            Movie = movie, Reviews = reviews,
            AverageRating = reviews.Count == 0 ? null : reviews.Average(r => r.Rating)
        });
    }

    public async Task<IActionResult> Create()
    {
        await LoadGenresAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        if (!ModelState.IsValid) { await LoadGenresAsync(); return View(movie); }
        await movies.CreateAsync(movie);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var movie = await movies.GetAsync(id);
        if (movie is null) return NotFound();
        await LoadGenresAsync(movie.GenreId);
        return View(movie);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
    {
        if (id != movie.Id) return NotFound();
        if (!ModelState.IsValid) { await LoadGenresAsync(movie.GenreId); return View(movie); }
        return await movies.EditAsync(movie) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    public async Task<IActionResult> Delete(int id)
    {
        var movie = await movies.GetAsync(id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) =>
        await movies.DeleteAsync(id) ? RedirectToAction(nameof(Index)) : NotFound();

    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int id, [Bind(Prefix = "NewReview")] ReviewInputModel input)
    {
        if (!ModelState.IsValid) TempData["Error"] = "Avis invalide : note de 1 à 5 et commentaire requis.";
        else
            try
            {
                await movies.AddReviewAsync(new Review
                {
                    MovieId = id, Rating = input.Rating, Comment = input.Comment,
                    Language = input.Language, Spoiler = input.Spoiler,
                    Tags = input.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList() ?? new()
                });
            }
            catch (Exception e) when (e is MongoException or TimeoutException)
            {
                TempData["Error"] = "L'avis n'a pas été enregistré.";
            }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadGenresAsync(Guid? selected = null) =>
        ViewBag.Genres = new SelectList(await movies.GetGenresAsync(), "Id", "Name", selected);
}
