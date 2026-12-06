using System.ComponentModel.DataAnnotations;

namespace BazaFilmow.Models;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Podaj tytuł filmu.")]
    [StringLength(150, ErrorMessage = "Tytul moze miec maksymalnie 150 znakow.")]
    [Display(Name = "Tytuł")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj dlugosc filmu.")]
    [Range(1, 1000, ErrorMessage = "Długość filmu musi być liczbą od 1 do 1000 minut.")]
    [Display(Name = "Długość (minuty)")]
    public int? DurationMinutes { get; set; }

    [Required(ErrorMessage = "Podaj reżysera.")]
    [StringLength(100, ErrorMessage = "Nazwa reżysera może mieć maksymalnie 100 znaków.")]
    [Display(Name = "Reżyser")]
    public string Director { get; set; } = string.Empty;
}
