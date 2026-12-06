using Microsoft.EntityFrameworkCore;
using UniversityMvc.Data;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<UniversityContext>(o=>o.UseSqlite("Data Source=university.db"));
var app=builder.Build();
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<UniversityContext>();db.Database.EnsureCreated();}
if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Home/Error");app.UseHsts();}
app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();
app.MapControllerRoute("default","{controller=Students}/{action=Index}/{id?}");
app.Run();