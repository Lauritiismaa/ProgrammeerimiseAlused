using System.ComponentModel.DataAnnotations;
namespace UniversityMvc.Models;
public class Student{
 public int Id{get;set;}
 [Required,StringLength(60)] public string FirstName{get;set;}="";
 [Required,StringLength(60)] public string LastName{get;set;}="";
 [EmailAddress] public string? Email{get;set;}
 [DataType(DataType.Date)] public DateTime EnrollmentDate{get;set;}=DateTime.Today;
 [Range(1,int.MaxValue,ErrorMessage="Vali osakond.")] [Display(Name="Osakond")] public int DepartmentId{get;set;}
 public Department? Department{get;set;}
 public ICollection<Enrollment> Enrollments{get;set;}=new List<Enrollment>();
}