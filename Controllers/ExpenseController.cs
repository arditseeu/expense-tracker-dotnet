using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class ExpensesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExpensesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Expenses
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var expenses = _context.Expenses
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.ExpenseDate)
                .ToList();

            // Get all categories for display
            var categories = _context.Categories.ToList();
            ViewBag.AllCategories = categories;

            return View(expenses);
        }

        // GET: Expenses/Create
        public IActionResult Create()
        {
            PopulateCategoriesDropdown();
            return View();
        }

        // POST: Expenses/Create
        [HttpPost]
        public IActionResult Create(Expense expense)
        {
            // Remove UserId from ModelState since we set it manually
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                expense.UserId = userId;
                expense.CreatedDate = DateTime.Now;

                _context.Expenses.Add(expense);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            PopulateCategoriesDropdown();
            return View(expense);
        }

        // GET: Expenses/Edit/5
        public IActionResult Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var expense = _context.Expenses.Find(id);

            if (expense == null || expense.UserId != userId)
            {
                return NotFound();
            }

            PopulateCategoriesDropdown();
            return View(expense);
        }

        // POST: Expenses/Edit/5
        [HttpPost]
        public IActionResult Edit(Expense expense)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (ModelState.IsValid)
            {
                var existingExpense = _context.Expenses.Find(expense.ExpenseId);

                if (existingExpense == null || existingExpense.UserId != userId)
                {
                    return NotFound();
                }

                existingExpense.Amount = expense.Amount;
                existingExpense.CategoryId = expense.CategoryId;
                existingExpense.Description = expense.Description;
                existingExpense.ExpenseDate = expense.ExpenseDate;

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateCategoriesDropdown();
            return View(expense);
        }

        // POST: Expenses/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var expense = _context.Expenses.Find(id);

            if (expense == null || expense.UserId != userId)
            {
                return NotFound();
            }

            _context.Expenses.Remove(expense);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        private void PopulateCategoriesDropdown()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var categories = _context.Categories
                .Where(c => c.IsDefault || c.UserId == userId)
                .ToList();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
        }
    }
}