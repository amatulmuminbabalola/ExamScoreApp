using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamScoreApp.Data;
using ExamScoreApp.Models;

namespace ExamScoreApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Student/Index — List all students
        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
            return View(students);
        }

        // GET: /Student/Create — Show the exam form
        public IActionResult Create()
        {
            return View(new Student());
        }

        // POST: /Student/Create — Process form & show result
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);

            // Compute and persist calculated values
            student.StoredTotal   = student.StoredTotal;
            student.StoredAverage = Math.Round(student.StoredAverage, 2);
            student.StoredGrade   = student.StoredGrade;
            student.CreatedAt     = DateTime.UtcNow;

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Result), new { id = student.Id });
        }

        // GET: /Student/Result/5 — Display result for one student
        public async Task<IActionResult> Result(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // GET: /Student/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}