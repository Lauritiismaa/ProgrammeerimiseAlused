using System.ComponentModel.DataAnnotations;
namespace UniversityMvc.Models;
public class Department{
 public int Id{get;set;}
 [Required,StringLength(80)] public string Name{get;set;}="";
 public ICollection<Student> Students{get;set;}=new List<Student>();
}