using ExpenseTracker.Data;
using ExpenseTracker.Models;

namespace ExpenseTracker.Utility
{
    public class DbSeeder
    {
        public static void SeedDefaultCategories(ApplicationDbContext context)
        {
            if (!context.Categories.Any(c => c.IsDefault))
            {
                var defaultCategories = new List<Category>
                {
                    new Category { CategoryName = "Food & Dining", IsDefault = true },
                    new Category { CategoryName = "Transportation", IsDefault = true },
                    new Category { CategoryName = "Shopping", IsDefault = true },
                    new Category { CategoryName = "Entertainment", IsDefault = true },
                    new Category { CategoryName = "Bills & Utilities", IsDefault = true },
                    new Category { CategoryName = "Healthcare", IsDefault = true },
                    new Category { CategoryName = "Education", IsDefault = true },
                    new Category { CategoryName = "Other", IsDefault = true }
                };

                context.Categories.AddRange(defaultCategories);
                context.SaveChanges();
            }
        }
    }
}