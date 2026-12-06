using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorTasks.Data;
using RazorTasks.Models;
namespace RazorTasks.Pages;
public class IndexModel(TaskContext db):PageModel{
 public IList<TaskItem> Tasks{get;private set;}=new List<TaskItem>();
 public async Task OnGetAsync()=>Tasks=await db.Tasks.AsNoTracking().OrderBy(t=>t.IsCompleted).ThenBy(t=>t.DueDate).ToListAsync();
}