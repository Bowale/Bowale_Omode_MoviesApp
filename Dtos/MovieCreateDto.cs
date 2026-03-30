using System.ComponentModel.DataAnnotations;

namespace MoviesApp.Dtos;

public class MovieCreateDto
{
    [Required]
    [RegularExpression(@"^[A-Z].*", ErrorMessage = "Title must start with a capital letter.")]
    public string Title { get; set; } = string.Empty;

    [Range(1900, 2025, ErrorMessage = "Release Year must be between 1900 and 2025.")]
    public int ReleaseYear { get; set; }

    [Required]
    [RegularExpression("^(Action|Comedy|Drama|Horror|SciFi)$", ErrorMessage = "Genre must be Action, Comedy, Drama, Horror, or SciFi.")]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Image URL")]
    public string ImgUrl { get; set; } = string.Empty;
}
