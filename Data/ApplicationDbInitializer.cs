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
        
        db.SaveChanges();
    }
}