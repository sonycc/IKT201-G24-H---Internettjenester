using scrumfin.Models;

namespace scrumfin.Data;

public class ApplicationDbInitializer
{
    public static void Initialize(ApplicationDbContext db)
    {
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        
        var saving1 = new Saving { Id = 1, Expense = "Groceries", CostOfExpense = 150 };
        var saving2 = new Saving { Id = 2, Expense = "Car Maintenance", CostOfExpense = 300 };
        var saving3 = new Saving { Id = 3, Expense = "Utilities", CostOfExpense = 100 };
        db.Savings.AddRange(saving1, saving2, saving3);
        
        var economy1 = new Economy { Id = 1, FixedExpense = "Rent", FixedExpenseCost = 1000 };
        var economy2 = new Economy { Id = 2, FixedExpense = "Car payment", FixedExpenseCost = 250 };
        var economy3 = new Economy { Id = 3, FixedExpense = "Utilities", FixedExpenseCost = 100 };
        db.Economies.AddRange(economy1, economy2, economy3);
        
        db.SaveChanges();
    }
}