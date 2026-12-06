using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovies.Data;
using MvcMovies.Models;
namespace MvcMovies.Controllers;
public class MoviesController(MovieContext db) : Controller
{
 public async Task<IActionResult> Index(string? search) { var q=db.Movies.AsNoTracking(); if(!string.IsNullOrWhiteSpace(search)) q=q.Where(x=>x.Title.Contains(search)||x.Genre.Contains(search)); ViewData["Search"]=search; return View(await q.OrderBy(x=>x.Title).ToListAsync()); }
 public async Task<IActionResult> Details(int? id) { if(id is null)return NotFound(); var x=await db.Movies.AsNoTracking().FirstOrDefaultAsync(m=>m.Id==id); return x is null?NotFound():View(x); }
 public IActionResult Create()=>View(new Movie());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(Movie movie) { if(!ModelState.IsValid)return View(movie); db.Add(movie); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
 public async Task<IActionResult> Edit(int? id) { if(id is null)return NotFound(); var x=await db.Movies.FindAsync(id); return x is null?NotFound():View(x); }
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id,Movie movie) { if(id!=movie.Id)return NotFound(); if(!ModelState.IsValid)return View(movie); db.Update(movie); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
 public async Task<IActionResult> Delete(int? id) { if(id is null)return NotFound(); var x=await db.Movies.AsNoTracking().FirstOrDefaultAsync(m=>m.Id==id); return x is null?NotFound():View(x); }
 [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) { var x=await db.Movies.FindAsync(id); if(x!=null){db.Remove(x);await db.SaveChangesAsync();} return RedirectToAction(nameof(Index)); }
}