namespace ExpenseTracker.ViewModels;

public class MonthlySummaryViewModel
{
    public int Year { get; set; }
    public List<string> Labels { get; set; } = new();
    public List<decimal> Totals { get; set; } = new();

    public decimal TotalYear { get; set; }
    public string BestMonthLabel { get; set; } = string.Empty;
    public decimal BestMonthAmount { get; set; }
}
