using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorTasks.Data;
using RazorTasks.Models;
namespace RazorTasks.Pages;
public class DeleteModel(TaskContext db):PageModel{
 [BindProperty] public TaskItem Item{get;set;}=new();
 public async Task<IActionResult> OnGetAsync(int id){var item=await db.Tasks.FindAsync(id);if(item is null)return NotFound();Item=item;return Page();}
 public async Task<IActionResult> OnPostAsync(){var item=await db.Tasks.FindAsync(Item.Id);if(item is not null){db.Tasks.Remove(item);await db.SaveChangesAsync();}return RedirectToPage("Index");}
}