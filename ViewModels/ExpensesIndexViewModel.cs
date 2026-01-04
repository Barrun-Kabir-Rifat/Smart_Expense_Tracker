using ExpenseTracker.Models;

namespace ExpenseTracker.ViewModels;

public class ExpensesIndexViewModel
{
    public IReadOnlyList<Expense> Expenses { get; init; } = Array.Empty<Expense>();

    public decimal TotalAmount { get; init; }
    public decimal ThisMonthAmount { get; init; }

    public Dictionary<ExpenseCategory, decimal> CategoryTotals { get; init; } = new();

    // Filters
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public ExpenseCategory? Category { get; init; }
    public string? Search { get; init; }
}
