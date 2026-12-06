using System.ComponentModel.DataAnnotations;
namespace MvcMovies.Models;
public class Movie
{
 public int Id { get; set; }
 [Required, StringLength(100, MinimumLength=2)] public string Title { get; set; } = "";
 [Required, StringLength(40)] public string Genre { get; set; } = "";
 [DataType(DataType.Date)] public DateTime ReleaseDate { get; set; } = DateTime.Today;
 [Range(0,100)] public decimal Price { get; set; }
}