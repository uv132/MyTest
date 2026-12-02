using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyTest.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MyTest.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _context;

        public ReviewsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Reviews (Bonus 1: Search & Filter)
        public async Task<IActionResult> Index(string? searchText, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Reviews
                .Include(r => r.Student)
                .Include(r => r.School)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(r =>
                    r.Content.Contains(searchText) ||
                    (r.Student != null && (r.Student.FirstName.Contains(searchText) || r.Student.LastName.Contains(searchText))) ||
                    (r.School != null && r.School.SchoolName.Contains(searchText)));
            }

            if (fromDate.HasValue)
            {
                query = query.Where(r => r.VisitDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(r => r.VisitDate <= toDate.Value);
            }

            ViewBag.SearchText = searchText;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            var reviews = await query
                .OrderByDescending(r => r.Id)
                .ToListAsync();

            return View(reviews);
        }

        // GET: Reviews/Create
        public IActionResult Create(int? schoolId)
        {
            PopulateDropdowns(null, schoolId);
            var model = new Review
            {
                VisitDate = DateTime.Today,
                SchoolId = schoolId
            };
            return View(model);
        }

        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (ModelState.IsValid)
            {
                if (review.SchoolId == null)
                {
                    var student = await _context.Student.FindAsync(review.StudentId);
                    if (student != null)
                    {
                        review.SchoolId = student.SchoolId;
                    }
                }

                _context.Add(review);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Review created successfully!";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(review.StudentId, review.SchoolId);
            return View(review);
        }

        // GET: Reviews/Edit/5 (Bonus 2)
        public async Task<IActionResult> Edit(int? id, int? schoolId)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            int? activeSchoolId = schoolId ?? review.SchoolId;
            review.SchoolId = activeSchoolId;

            PopulateDropdowns(schoolId.HasValue ? null : review.StudentId, activeSchoolId);
            return View(review);
        }

        // POST: Reviews/Edit/5 (Bonus 2)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Review review)
        {
            if (id != review.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                if (review.SchoolId == null)
                {
                    var student = await _context.Student.FindAsync(review.StudentId);
                    if (student != null)
                    {
                        review.SchoolId = student.SchoolId;
                    }
                }

                _context.Update(review);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Review updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(review.StudentId, review.SchoolId);
            return View(review);
        }

        private void PopulateDropdowns(object? selectedStudent = null, object? selectedSchool = null)
        {
            var studentsQuery = _context.Student
                .Include(s => s.School)
                .Where(s => s.SchoolId > 0);

            if (selectedSchool != null)
            {
                int schoolId = Convert.ToInt32(selectedSchool);
                studentsQuery = studentsQuery.Where(s => s.SchoolId == schoolId);
            }
            else
            {
                studentsQuery = studentsQuery.Where(s => false);
            }

            var studentsList = studentsQuery
                .Select(s => new
                {
                    Id = s.Id,
                    FullName = s.FirstName + " " + s.LastName
                })
                .ToList();

            ViewBag.StudentId = new SelectList(studentsList, "Id", "FullName", selectedStudent);
            ViewBag.SchoolId = new SelectList(_context.School.ToList(), "SchoolId", "SchoolName", selectedSchool);
        }
    }
}