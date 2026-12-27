using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers;

public class GenreController(IMovieService movies) : Controller
{
    public async Task<IActionResult> Index() => View(await movies.GetGenresAsync());

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);
        await movies.CreateGenreAsync(genre);
        return RedirectToAction(nameof(Index));
    }
}
