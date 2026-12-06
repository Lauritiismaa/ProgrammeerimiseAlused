using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorTasks.Data;
using RazorTasks.Models;
namespace RazorTasks.Pages;
public class DetailsModel(TaskContext db):PageModel{
 public TaskItem? Item{get;private set;}
 public async Task<IActionResult> OnGetAsync(int id){Item=await db.Tasks.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);return Item is null?NotFound():Page();}
}