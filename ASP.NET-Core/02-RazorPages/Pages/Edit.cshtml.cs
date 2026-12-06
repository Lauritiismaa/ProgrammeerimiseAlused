using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorTasks.Data;
using RazorTasks.Models;
namespace RazorTasks.Pages;
public class EditModel(TaskContext db):PageModel{
 [BindProperty] public TaskItem Task{get;set;}=new();
 public async Task<IActionResult> OnGetAsync(int id){var item=await db.Tasks.FindAsync(id);if(item is null)return NotFound();Task=item;return Page();}
 public async Task<IActionResult> OnPostAsync(){if(!ModelState.IsValid)return Page();if(!await db.Tasks.AnyAsync(x=>x.Id==Task.Id))return NotFound();db.Attach(Task).State=EntityState.Modified;await db.SaveChangesAsync();return RedirectToPage("Index");}
}