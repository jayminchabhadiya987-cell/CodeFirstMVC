using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodeFirstMVC.Data;
using CodeFirstMVC.Models;

namespace CodeFirstMVC.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var students = _context.Students
                .Include(s => s.Department)
                .ToList();

            return View(students);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = _context.Departments.ToList();
            ViewBag.Degrees = _context.Degrees.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student, int[] selectedDegrees)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = _context.Departments.ToList();
                ViewBag.Degrees = _context.Degrees.ToList();
                return View(student);
            }

            _context.Students.Add(student);
            _context.SaveChanges();

            if (selectedDegrees != null)
            {
                foreach (var degreeId in selectedDegrees)
                {
                    _context.StudentDegrees.Add(new StudentDegree
                    {
                        StudentId = student.StudentId,
                        DegreeId = degreeId
                    });
                }
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

    
        public IActionResult Edit(int id)
        {
            var student = _context.Students
                .Include(s => s.StudentDegrees)
                .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            ViewBag.Departments = _context.Departments.ToList();
            ViewBag.Degrees = _context.Degrees.ToList();

            ViewBag.SelectedDegrees = _context.StudentDegrees
                .Where(sd => sd.StudentId == id)
                .Select(sd => sd.DegreeId)
                .ToList();

            return View(student);
        }


        [HttpPost]
        public IActionResult Edit(Student student, int[] selectedDegrees)
        {
            var data = _context.Students
               .Include(s => s.StudentDegrees)
               .FirstOrDefault(s => s.StudentId == student.StudentId);

            data.StudentName = student.StudentName;
            data.DepartmentId = student.DepartmentId;   
            data.JoinDate = student.JoinDate;
            data.Gender = student.Gender;
            data.StudentDegrees = student.StudentDegrees;
            

            _context.Students.Update(data);
            _context.SaveChanges();

         
            var oldDegrees = _context.StudentDegrees
                .Where(sd => sd.StudentId == student.StudentId)
                .ToList();

            _context.StudentDegrees.RemoveRange(oldDegrees);
            _context.SaveChanges();

        
            if (selectedDegrees != null)
            {
                foreach (var degreeId in selectedDegrees)
                {
                    _context.StudentDegrees.Add(new StudentDegree
                    {
                        StudentId = student.StudentId,
                        DegreeId = degreeId
                    });
                }
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var student = _context.Students
                .Include(s => s.StudentDegrees)
                .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
                return NotFound();

 
            var degrees = _context.StudentDegrees
                .Where(sd => sd.StudentId == id)
                .ToList();

            _context.StudentDegrees.RemoveRange(degrees);
            _context.Students.Remove(student);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var student = _context.Students
                .Include(s => s.Department)
                .Include(s => s.StudentDegrees)
                    .ThenInclude(sd => sd.Degree)
                .FirstOrDefault(s => s.StudentId == id);
            if (student == null)
                return NotFound();
            return View(student);
        }
    }
}
