using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class BudgetsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BudgetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Budgets
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            // Get budgets for current month
            var budgets = _context.Budgets
                .Where(b => b.UserId == userId && b.Month == currentMonth && b.Year == currentYear)
                .ToList();

            // Calculate total spent this month
            var totalSpent = _context.Expenses
                .Where(e => e.UserId == userId && e.ExpenseDate.Month == currentMonth && e.ExpenseDate.Year == currentYear)
                .Sum(e => (decimal?)e.Amount) ?? 0;

            ViewBag.TotalSpent = totalSpent;
            ViewBag.CurrentMonth = DateTime.Now.ToString("MMMM yyyy");
            ViewBag.AllCategories = _context.Categories.ToList();

            return View(budgets);
        }

        // GET: Budgets/Create
        public IActionResult Create()
        {
            PopulateCategoriesDropdown();

            var model = new Budget
            {
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year
            };

            return View(model);
        }

        // POST: Budgets/Create
        [HttpPost]
        public IActionResult Create(Budget budget)
        {
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                budget.UserId = userId;

                // Check if budget already exists for this month/year/category
                var exists = _context.Budgets.Any(b =>
                    b.UserId == userId &&
                    b.Month == budget.Month &&
                    b.Year == budget.Year &&
                    b.CategoryId == budget.CategoryId);

                if (exists)
                {
                    ModelState.AddModelError("", "Budget for this month and category already exists.");
                    PopulateCategoriesDropdown();
                    return View(budget);
                }

                _context.Budgets.Add(budget);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            PopulateCategoriesDropdown();
            return View(budget);
        }

        // GET: Budgets/Edit/5
        public IActionResult Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var budget = _context.Budgets.Find(id);

            if (budget == null || budget.UserId != userId)
            {
                return NotFound();
            }

            PopulateCategoriesDropdown();
            return View(budget);
        }

        // POST: Budgets/Edit/5
        [HttpPost]
        public IActionResult Edit(Budget budget)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                var existingBudget = _context.Budgets.Find(budget.BudgetId);

                if (existingBudget == null || existingBudget.UserId != userId)
                {
                    return NotFound();
                }

                existingBudget.Amount = budget.Amount;
                existingBudget.CategoryId = budget.CategoryId;
                existingBudget.Month = budget.Month;
                existingBudget.Year = budget.Year;

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateCategoriesDropdown();
            return View(budget);
        }

        // POST: Budgets/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var budget = _context.Budgets.Find(id);

            if (budget == null || budget.UserId != userId)
            {
                return NotFound();
            }

            _context.Budgets.Remove(budget);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        private void PopulateCategoriesDropdown()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var categories = _context.Categories
                .Where(c => c.IsDefault || c.UserId == userId)
                .ToList();

            // Add "Total Budget" option
            var categoryList = new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "Total Budget (All Categories)" }
            };

            foreach (var cat in categories)
            {
                categoryList.Add(new SelectListItem { Value = cat.CategoryId.ToString(), Text = cat.CategoryName });
            }

            ViewBag.Categories = categoryList;
        }
    }
}