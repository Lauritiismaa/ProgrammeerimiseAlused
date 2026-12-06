using Microsoft.EntityFrameworkCore;
using MvcMovies.Models;
namespace MvcMovies.Data;
public class MovieContext(DbContextOptions<MovieContext> options) : DbContext(options)
{
 public DbSet<Movie> Movies => Set<Movie>();
 protected override void OnModelCreating(ModelBuilder b) => b.Entity<Movie>().HasData(
  new Movie { Id=1, Title="The Matrix", Genre="Sci-Fi", ReleaseDate=new DateTime(1999,3,31), Price=9.99m },
  new Movie { Id=2, Title="Interstellar", Genre="Sci-Fi", ReleaseDate=new DateTime(2014,11,7), Price=12.50m },
  new Movie { Id=3, Title="The Grand Budapest Hotel", Genre="Comedy", ReleaseDate=new DateTime(2014,3,28), Price=8.75m });
}