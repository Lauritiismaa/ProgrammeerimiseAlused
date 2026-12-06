using Microsoft.EntityFrameworkCore;
using RazorTasks.Models;
namespace RazorTasks.Data;
public class TaskContext(DbContextOptions<TaskContext> options):DbContext(options){public DbSet<TaskItem> Tasks=>Set<TaskItem>();}