using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorTasks.Data;
using RazorTasks.Models;
namespace RazorTasks.Pages;
public class CreateModel(TaskContext db):PageModel{
 [BindProperty] public TaskItem Task{get;set;}=new();
 public void OnGet(){}
 public async Task<IActionResult> OnPostAsync(){if(!ModelState.IsValid)return Page();db.Tasks.Add(Task);await db.SaveChangesAsync();return RedirectToPage("Index");}
}