using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace ExpenseTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [Authorize]
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            // Total spent this month
            var totalSpent = _context.Expenses
                .Where(e => e.UserId == userId && e.ExpenseDate.Month == currentMonth && e.ExpenseDate.Year == currentYear)
                .Sum(e => (decimal?)e.Amount) ?? 0;

            // Total transactions this month
            var totalTransactions = _context.Expenses
                .Count(e => e.UserId == userId && e.ExpenseDate.Month == currentMonth && e.ExpenseDate.Year == currentYear);

            // Total budget for this month
            var totalBudget = _context.Budgets
                .Where(b => b.UserId == userId && b.Month == currentMonth && b.Year == currentYear)
                .Sum(b => (decimal?)b.Amount) ?? 0;

            // Budget remaining
            var budgetRemaining = totalBudget - totalSpent;

            // Expenses by category (for pie chart)
            var expensesByCategory = _context.Expenses
                .Where(e => e.UserId == userId && e.ExpenseDate.Month == currentMonth && e.ExpenseDate.Year == currentYear)
                .GroupBy(e => e.CategoryId)
                .Select(g => new
                {
                    CategoryId = g.Key,
                    Total = g.Sum(e => e.Amount)
                })
                .ToList();

            var categories = _context.Categories.ToList();
            var chartData = new List<dynamic>();

            foreach (var expense in expensesByCategory)
            {
                var category = categories.FirstOrDefault(c => c.CategoryId == expense.CategoryId);
                chartData.Add(new
                {
                    CategoryName = category?.CategoryName ?? "Unknown",
                    Amount = expense.Total
                });
            }

            // Recent 5 transactions
            var recentExpenses = _context.Expenses
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.ExpenseDate)
                .Take(5)
                .ToList();

            // Pass data to view
            ViewBag.TotalSpent = totalSpent;
            ViewBag.TotalTransactions = totalTransactions;
            ViewBag.TotalBudget = totalBudget;
            ViewBag.BudgetRemaining = budgetRemaining;
            ViewBag.ChartData = chartData;
            ViewBag.RecentExpenses = recentExpenses;
            ViewBag.AllCategories = categories;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}