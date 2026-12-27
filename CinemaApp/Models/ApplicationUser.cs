using Microsoft.AspNetCore.Identity;

namespace CinemaApp.Models;

public class ApplicationUser : IdentityUser
{
    public string City { get; set; } = string.Empty;
    public int? CustomerId { get; set; } // référence logique : le client est dans une autre base
}
