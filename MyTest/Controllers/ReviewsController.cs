using Microsoft.AspNetCore.Mvc;
using MyTest.Models;

namespace MyTest.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _context;

        public ReviewsController(AppDbContext context)
        {
            _context = context;
        }

        // הצגת הטופס למשתמש
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // קבלת הנתונים מהטופס ושמירה במסד הנתונים
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (ModelState.IsValid)
            {
                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }

            return View(review);
        }
    }
}