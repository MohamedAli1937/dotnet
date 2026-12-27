using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaApp.Controllers;

[Authorize(Roles = "Admin")]
public class CustomerController(ICustomerService customers) : Controller
{
    public async Task<IActionResult> Index() => View(await customers.GetAllAsync());

    public async Task<IActionResult> Create()
    {
        await LoadAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Email,MembershipTypeId")] Customer customer)
    {
        if (!ModelState.IsValid)
        {
            await LoadAsync();
            ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return View(customer);
        }
        await customers.CreateAsync(customer);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadAsync() =>
        ViewBag.Memberships = new SelectList(await customers.GetMembershipsAsync(), "Id", "Name");
}
