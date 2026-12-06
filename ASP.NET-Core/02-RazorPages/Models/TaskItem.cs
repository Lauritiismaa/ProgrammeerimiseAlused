using System.ComponentModel.DataAnnotations;
namespace RazorTasks.Models;
public class TaskItem {
 public int Id {get;set;}
 [Required,StringLength(120,MinimumLength=2)] public string Title {get;set;}="";
 [StringLength(500)] public string? Description {get;set;}
 public bool IsCompleted {get;set;}
 [DataType(DataType.Date)] public DateTime? DueDate {get;set;}
}