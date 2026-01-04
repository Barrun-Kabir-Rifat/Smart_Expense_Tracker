using ExpenseTracker.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Keep InMemory DB (as you requested)
builder.Services.AddDbContext<ExpenseTrackerDbContext>(options =>
    options.UseInMemoryDatabase("ExpenseTrackerDb"));

var app = builder.Build();

// Seed some demo data (safe with InMemory DB)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseTrackerDbContext>();
    if (!db.Expenses.Any())
    {
        db.Expenses.AddRange(new[]
        {
            new Expense { Amount = 120, Date = DateTime.Today, Category = ExpenseCategory.Food, PaymentMethod = PaymentMethod.Cash, Title = "Lunch", Notes = "Rice + curry" },
            new Expense { Amount = 60, Date = DateTime.Today.AddDays(-1), Category = ExpenseCategory.Transport, PaymentMethod = PaymentMethod.MobileBanking, Title = "Bus", Notes = "To campus" },
            new Expense { Amount = 1500, Date = DateTime.Today.AddDays(-3), Category = ExpenseCategory.Bills, PaymentMethod = PaymentMethod.BankTransfer, Title = "Internet bill" },
            new Expense { Amount = 350, Date = DateTime.Today.AddDays(-6), Category = ExpenseCategory.Shopping, PaymentMethod = PaymentMethod.Card, Title = "Groceries" },
        });

        db.SaveChanges();
    }
}

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
