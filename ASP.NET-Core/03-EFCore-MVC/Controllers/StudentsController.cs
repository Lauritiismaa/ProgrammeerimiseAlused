using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityMvc.Data;
using UniversityMvc.Models;
namespace UniversityMvc.Controllers;
public class StudentsController(UniversityContext db):Controller{
 public async Task<IActionResult> Index(string? search){IQueryable<Student> q=db.Students.Include(s=>s.Department).AsNoTracking();if(!string.IsNullOrWhiteSpace(search))q=q.Where(s=>s.FirstName.Contains(search)||s.LastName.Contains(search));ViewData["Search"]=search;return View(await q.OrderBy(s=>s.LastName).ToListAsync());}
 public async Task<IActionResult> Details(int? id){if(id is null)return NotFound();var s=await db.Students.Include(x=>x.Department).Include(x=>x.Enrollments).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);return s is null?NotFound():View(s);}
 public async Task<IActionResult> Create(){await LoadDepartments();return View(new Student());}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(Student student){if(!ModelState.IsValid){await LoadDepartments(student.DepartmentId);return View(student);}db.Add(student);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 public async Task<IActionResult> Edit(int? id){if(id is null)return NotFound();var s=await db.Students.FindAsync(id);if(s is null)return NotFound();await LoadDepartments(s.DepartmentId);return View(s);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id,Student student){if(id!=student.Id)return NotFound();if(!ModelState.IsValid){await LoadDepartments(student.DepartmentId);return View(student);}db.Update(student);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 public async Task<IActionResult> Delete(int? id){if(id is null)return NotFound();var s=await db.Students.Include(x=>x.Department).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);return s is null?NotFound():View(s);}
 [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id){var s=await db.Students.FindAsync(id);if(s is not null){db.Remove(s);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
 private async Task LoadDepartments(int? selected=null)=>ViewBag.DepartmentId=new SelectList(await db.Departments.AsNoTracking().OrderBy(d=>d.Name).ToListAsync(),"Id","Name",selected);
}