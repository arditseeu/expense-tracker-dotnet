# Expense Tracker Application

**Team Members:**
- Ardit Avdiji – 131755
- Venhar Arifi – 131705

**Date:** January 2026

## Project Overview
The Expense Tracker App is an ASP.NET Core MVC application designed to help users manage personal finances by tracking expenses, categorizing spending, and monitoring budgets.

## Features
- User Registration and Authentication
- Add, Edit, Delete Expenses
- Categorize Expenses (8 default categories + custom)
- Set Monthly Budgets
- Dashboard with Visual Analytics (Pie Chart)
- Recent Transaction History

## Technology Stack
- **Backend:** ASP.NET Core MVC (.NET 10.0)
- **Database:** SQL Server with Entity Framework Core
- **Authentication:** ASP.NET Core Identity
- **Frontend:** Razor Views, Bootstrap 5, Chart.js
- **Tools:** Visual Studio 2022, SSMS

## Database Tables
1. **Users** - User accounts (via Identity)
2. **Categories** - Expense categories
3. **Expenses** - Expense records
4. **Budgets** - Monthly budget tracking

## How to Run

### Prerequisites
- Visual Studio 2022
- SQL Server 2022 Express
- .NET 10.0 SDK

### Steps
1. Open `ExpenseTracker.sln` in Visual Studio
2. Update connection string in `appsettings.json` if needed
3. Open Package Manager Console
4. Run: `Update-Database`
5. Press F5 to run the application
6. Register a new account to start tracking expenses

## Default Login
No default account - you must register first.

## Default Categories
- Food & Dining
- Transportation
- Shopping
- Entertainment
- Bills & Utilities
- Healthcare
- Education
- Other

## Project Structure
```
ExpenseTracker/
├── Controllers/
│   ├── AccountController.cs
│   ├── BudgetsController.cs
│   ├── CategoriesController.cs
│   ├── ExpensesController.cs
│   └── HomeController.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── Budget.cs
│   ├── Category.cs
│   └── Expense.cs
├── Views/
│   ├── Account/
│   ├── Budgets/
│   ├── Categories/
│   ├── Expenses/
│   └── Home/
├── Data/
│   └── ApplicationDbContext.cs
├── ViewModels/
│   ├── LoginViewModel.cs
│   └── RegisterViewModel.cs
└── Utility/
    └── DbSeeder.cs
```


## Future Enhancements
- Export expenses to CSV/PDF
- Monthly expense reports
- Recurring expense tracking
- Multi-currency support
- Mobile app version

## License
This project was created for educational purposes as part of Programming in .NET course.