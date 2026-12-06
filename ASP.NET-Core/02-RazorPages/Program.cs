using Microsoft.EntityFrameworkCore;
using RazorTasks.Data;
using RazorTasks.Models;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<TaskContext>(o=>o.UseSqlite("Data Source=tasks.db"));
var app=builder.Build();
using(var scope=app.Services.CreateScope()){
 var db=scope.ServiceProvider.GetRequiredService<TaskContext>(); db.Database.EnsureCreated();
 if(!db.Tasks.Any()){db.Tasks.AddRange(new TaskItem{Title="Tutvu Razor Pages struktuuriga",IsCompleted=true},new TaskItem{Title="Loo esimene PageModel",DueDate=DateTime.Today.AddDays(3)},new TaskItem{Title="Katseta EF Core andmebaasi",DueDate=DateTime.Today.AddDays(7)});db.SaveChanges();}
}
if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Error");app.UseHsts();}
app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();app.MapRazorPages();app.Run();