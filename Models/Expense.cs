using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models;

public enum ExpenseCategory
{
    Food,
    Transport,
    Bills,
    Shopping,
    Health,
    Education,
    Entertainment,
    Savings,
    Other
}

public enum PaymentMethod
{
    Cash,
    Card,
    MobileBanking,
    BankTransfer,
    Other
}

public class Expense
{
    public int Id { get; set; }

    [Required]
    [Range(0.01, 1_000_000)]
    [Display(Name = "Amount (৳)")]
    public decimal Amount { get; set; }

    [Required]
    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [Required]
    [Display(Name = "Category")]
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Other;

    [Display(Name = "Payment")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [StringLength(80)]
    public string? Title { get; set; }

    [StringLength(250)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
