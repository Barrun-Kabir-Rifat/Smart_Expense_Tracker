using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Models;

public class ExpenseTrackerDbContext : DbContext
{
    public DbSet<Expense> Expenses => Set<Expense>();

    public ExpenseTrackerDbContext(DbContextOptions<ExpenseTrackerDbContext> options)
        : base(options)
    {
    }
}
