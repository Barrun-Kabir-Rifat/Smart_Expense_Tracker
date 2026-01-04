using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers;

public class ReportsController : Controller
{
    private readonly ExpenseTrackerDbContext _context;

    public ReportsController(ExpenseTrackerDbContext context)
    {
        _context = context;
    }

    // Monthly summary chart (no DB change; uses the existing EF Core InMemory DB)
    [HttpGet]
    public async Task<IActionResult> MonthlySummary(int? year)
    {
        var y = year ?? DateTime.Today.Year;

        // Pull expenses for the given year
        var yearExpenses = await _context.Expenses
            .AsNoTracking()
            .Where(e => e.Date.Year == y)
            .ToListAsync();

        // Group totals by month
        var totalsByMonth = yearExpenses
            .GroupBy(e => e.Date.Month)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

        var labels = Enumerable.Range(1, 12)
            .Select(m => new DateTime(y, m, 1).ToString("MMM"))
            .ToList();

        var totals = Enumerable.Range(1, 12)
            .Select(m => totalsByMonth.TryGetValue(m, out var v) ? v : 0m)
            .ToList();

        var totalYear = totals.Sum();
        var maxValue = totals.Count > 0 ? totals.Max() : 0m;
        var maxMonthIndex = totals.Count > 0 ? totals.IndexOf(maxValue) : 0;
        var bestMonthLabel = labels.Count > 0 ? labels[maxMonthIndex] : "";

        var vm = new MonthlySummaryViewModel
        {
            Year = y,
            Labels = labels,
            Totals = totals,
            TotalYear = totalYear,
            BestMonthLabel = bestMonthLabel,
            BestMonthAmount = maxValue
        };

        return View(vm);
    }
}
