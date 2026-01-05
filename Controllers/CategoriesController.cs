using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get default categories + user's custom categories
            var categories = _context.Categories
                .Where(c => c.IsDefault || c.UserId == userId)
                .OrderBy(c => c.CategoryName)
                .ToList();

            return View(categories);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        [HttpPost]
        public IActionResult Create(Category category)
        {
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                category.UserId = userId;
                category.IsDefault = false;

                _context.Categories.Add(category);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        // GET: Categories/Edit/5
        public IActionResult Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var category = _context.Categories.Find(id);

            if (category == null || category.UserId != userId)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Edit/5
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                var existingCategory = _context.Categories.Find(category.CategoryId);

                if (existingCategory == null || existingCategory.UserId != userId)
                {
                    return NotFound();
                }

                existingCategory.CategoryName = category.CategoryName;
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var category = _context.Categories.Find(id);

            if (category == null || category.UserId != userId || category.IsDefault)
            {
                return NotFound();
            }

            // Check if category is used in any expenses
            var hasExpenses = _context.Expenses.Any(e => e.CategoryId == id);
            if (hasExpenses)
            {
                TempData["Error"] = "Cannot delete category that has expenses associated with it.";
                return RedirectToAction("Index");
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}