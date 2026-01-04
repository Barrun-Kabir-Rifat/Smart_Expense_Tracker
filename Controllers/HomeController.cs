using System.Diagnostics;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ExpenseTrackerDbContext _context;

    public HomeController(ILogger<HomeController> logger, ExpenseTrackerDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }
    public IActionResult AboutUs()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Expenses(DateTime? from, DateTime? to, ExpenseCategory? category, string? search)
    {
        var query = _context.Expenses.AsNoTracking().AsQueryable();

        if (from != null) query = query.Where(e => e.Date.Date >= from.Value.Date);
        if (to != null) query = query.Where(e => e.Date.Date <= to.Value.Date);
        if (category != null) query = query.Where(e => e.Category == category.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(e =>
                (e.Title != null && EF.Functions.Like(e.Title, $"%{s}%")) ||
                (e.Notes != null && EF.Functions.Like(e.Notes, $"%{s}%")));
        }

        var expenses = await query
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .ToListAsync();

        var total = expenses.Sum(x => x.Amount);

        var now = DateTime.Today;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var monthTotal = await _context.Expenses.AsNoTracking()
            .Where(e => e.Date.Date >= monthStart && e.Date.Date <= now)
            .SumAsync(e => (decimal?)e.Amount) ?? 0m;

        var categoryTotals = expenses
            .GroupBy(e => e.Category)
            .OrderByDescending(g => g.Sum(x => x.Amount))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

        var vm = new ExpensesIndexViewModel
        {
            Expenses = expenses,
            TotalAmount = total,
            ThisMonthAmount = monthTotal,
            CategoryTotals = categoryTotals,
            From = from,
            To = to,
            Category = category,
            Search = search
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> CreateEditExpense(int? id)
    {
        if (id == null)
        {
            return View(new Expense());
        }

        var expenseInDb = await _context.Expenses.SingleOrDefaultAsync(expense => expense.Id == id);
        if (expenseInDb == null)
        {
            TempData["Toast"] = "Expense not found.";
            return RedirectToAction(nameof(Expenses));
        }

        return View(expenseInDb);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEditExpenseForm(Expense model)
    {
        if (!ModelState.IsValid)
        {
            return View("CreateEditExpense", model);
        }

        if (model.Id == 0)
        {
            model.CreatedAt = DateTime.UtcNow;
            _context.Expenses.Add(model);
            TempData["Toast"] = "Expense added.";
        }
        else
        {
            var existing = await _context.Expenses.SingleOrDefaultAsync(e => e.Id == model.Id);
            if (existing == null)
            {
                TempData["Toast"] = "Expense not found.";
                return RedirectToAction(nameof(Expenses));
            }

            existing.Amount = model.Amount;
            existing.Date = model.Date;
            existing.Category = model.Category;
            existing.PaymentMethod = model.PaymentMethod;
            existing.Title = model.Title;
            existing.Notes = model.Notes;

            TempData["Toast"] = "Expense updated.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Expenses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExpense(int id)
    {
        var expenseInDb = await _context.Expenses.SingleOrDefaultAsync(expense => expense.Id == id);
        if (expenseInDb == null)
        {
            TempData["Toast"] = "Expense not found.";
            return RedirectToAction(nameof(Expenses));
        }

        _context.Expenses.Remove(expenseInDb);
        await _context.SaveChangesAsync();
        TempData["Toast"] = "Expense deleted.";
        return RedirectToAction(nameof(Expenses));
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
