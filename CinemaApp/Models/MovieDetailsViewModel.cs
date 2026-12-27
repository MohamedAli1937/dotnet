using System.ComponentModel.DataAnnotations;

namespace CinemaApp.Models;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public IReadOnlyList<Review> Reviews { get; set; } = Array.Empty<Review>();
    public double? AverageRating { get; set; }
    public ReviewInputModel NewReview { get; set; } = new();
}

public class ReviewInputModel
{
    [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Le commentaire est obligatoire.")]
    public string Comment { get; set; } = string.Empty;

    public string? Language { get; set; }
    public bool? Spoiler { get; set; }
    public string? Tags { get; set; }
}
