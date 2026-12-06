using Microsoft.EntityFrameworkCore;
using UniversityMvc.Models;
namespace UniversityMvc.Data;
public class UniversityContext(DbContextOptions<UniversityContext> options):DbContext(options){
 public DbSet<Student> Students=>Set<Student>();
 public DbSet<Department> Departments=>Set<Department>();
 public DbSet<Enrollment> Enrollments=>Set<Enrollment>();
 protected override void OnModelCreating(ModelBuilder b){
  b.Entity<Department>().HasData(new Department{Id=1,Name="IT"},new Department{Id=2,Name="Ärijuhtimine"});
  b.Entity<Student>().HasData(new Student{Id=1,FirstName="Mari",LastName="Tamm",Email="mari@example.com",EnrollmentDate=new DateTime(2025,9,1),DepartmentId=1},new Student{Id=2,FirstName="Jaan",LastName="Kask",Email="jaan@example.com",EnrollmentDate=new DateTime(2025,9,1),DepartmentId=2});
  b.Entity<Enrollment>().HasData(new Enrollment{Id=1,StudentId=1,CourseName="Programmeerimise alused",Grade=5},new Enrollment{Id=2,StudentId=1,CourseName="Andmebaasid",Grade=4},new Enrollment{Id=3,StudentId=2,CourseName="Majanduse alused",Grade=4});
 }
}