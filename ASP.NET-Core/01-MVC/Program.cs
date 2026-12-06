using Microsoft.EntityFrameworkCore;
using MvcMovies.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MovieContext>(o => o.UseSqlite("Data Source=movies.db"));
var app = builder.Build();
using (var scope = app.Services.CreateScope()) { var db=scope.ServiceProvider.GetRequiredService<MovieContext>(); db.Database.EnsureCreated(); }
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting();
app.MapControllerRoute("default","{controller=Movies}/{action=Index}/{id?}");
app.Run();