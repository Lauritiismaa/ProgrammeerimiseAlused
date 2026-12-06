using System.ComponentModel.DataAnnotations;
namespace UniversityMvc.Models;
public class Enrollment{
 public int Id{get;set;}
 public int StudentId{get;set;}
 public Student? Student{get;set;}
 [Required,StringLength(100)] public string CourseName{get;set;}="";
 [Range(0,5)] public int? Grade{get;set;}
}