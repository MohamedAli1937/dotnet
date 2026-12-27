using Microsoft.AspNetCore.Mvc;
using TP1.Models;
using TP1.ViewModels;

namespace TP1.Controllers;

public class MovieController : Controller
{
    private static readonly List<Movie> Movies = new()
    {
        new() { Id = 1, Name = "Inception" },
        new() { Id = 2, Name = "The Matrix" },
        new() { Id = 3, Name = "Interstellar" },
        new() { Id = 4, Name = "Blade Runner 2049" }
    };

    private static readonly List<Customer> Customers = new()
    {
        new() { Id = 1, Name = "Amal Ben Salah" },
        new() { Id = 2, Name = "Youssef Trabelsi" }
    };

    [HttpGet("/")]
    [HttpGet("/Movie")]
    [HttpGet("/Movie/Index")]
    public IActionResult Index() => View(Movies);

    [HttpGet("/Movie/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var movie = Movies.FirstOrDefault(m => m.Id == id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpGet("/Movie/Edit/{id:int}")]
    public IActionResult Edit(int id) => Content("Test Id " + id);

    [HttpGet("/Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
    public IActionResult ByRelease(int year, int? month) => Release(year, month);

    public IActionResult ByReleaseConvention(int year, int? month) => Release(year, month);

    private IActionResult Release(int year, int? month) =>
        Content(month is null ? $"Films de {year}" : $"Films de {month:00}/{year}");

    [HttpGet("/Movie/Customers/{id:int}")]
    public IActionResult WithCustomers(int id)
    {
        var movie = Movies.FirstOrDefault(m => m.Id == id);
        if (movie is null) return NotFound();
        return View(new MovieCustomerViewModel { Movie = movie, Customers = Customers });
    }

    [HttpGet("/Movie/CustomerDetails/{id:int}")]
    public IActionResult CustomerDetails(int id) =>
        Content(Customers.FirstOrDefault(c => c.Id == id)?.Name ?? "Client introuvable");
}
