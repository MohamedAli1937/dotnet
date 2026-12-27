using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers;

[Authorize]
public class RentalController(IRentalService rentals, ICustomerService customers,
    UserManager<ApplicationUser> users) : Controller
{
    private async Task<int> CustomerIdAsync() =>
        await customers.EnsureForUserAsync((await users.GetUserAsync(User))!);

    [HttpPost("/Rental/Louer/{movieId:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var error = await rentals.RentAsync(movieId, await CustomerIdAsync());
        if (error is null) return RedirectToAction(nameof(MesLocations));
        TempData["Error"] = error;
        return RedirectToAction("Details", "Movie", new { id = movieId });
    }

    public async Task<IActionResult> MesLocations() =>
        View(await rentals.GetRentalHistoryAsync(await CustomerIdAsync()));

    public async Task<IActionResult> Details(int id)
    {
        var rental = await rentals.GetOwnedAsync(id, await CustomerIdAsync());
        return rental is null ? NotFound() : View(rental);
    }
}
