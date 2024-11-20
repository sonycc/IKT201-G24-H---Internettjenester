using Microsoft.AspNetCore.Identity;
using scrumfin.Models;

namespace scrumfin.Data;

public class ApplicationDbInitializer
{
    public static void Initialize(ApplicationDbContext db, UserManager<ScrumfinUser> um, RoleManager<IdentityRole> rm)
    {
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        
        var adminRole = new IdentityRole("Admin");
        rm.CreateAsync(adminRole).Wait();
        
        var admin = new ScrumfinUser { UserName = "admin@uia.no", Email = "admin@uia.no", EmailConfirmed = true, Nickname = "Fer", Income = 10000 };
        um.CreateAsync(admin, "Password1.").Wait();
        var admin2 = new ScrumfinUser { UserName = "fer@uia.no", Email = "fer@uia.no", EmailConfirmed = true, Nickname = "FerTheBear", Income = 100000 };
        um.CreateAsync(admin2, "Password1.").Wait();
        
        var saving1 = new Saving { Id = 1, Expense = "Groceries", CostOfExpense = 150, userId = admin.Id };
        var saving2 = new Saving { Id = 2, Expense = "Car Maintenance", CostOfExpense = 300, userId = admin.Id };
        var saving3 = new Saving { Id = 3, Expense = "Utilities", CostOfExpense = 100, userId = admin.Id };
        
        var saving4 = new Saving { Id = 4, Expense = "Groceries", CostOfExpense = 150, userId = admin2.Id };
        var saving5 = new Saving { Id = 5, Expense = "Car Maintenance", CostOfExpense = 300, userId = admin2.Id };
        var saving6 = new Saving { Id = 6, Expense = "Utilities", CostOfExpense = 100, userId = admin2.Id };
        db.Savings.AddRange(saving1, saving2, saving3, saving4, saving5, saving6);
        
        var economy1 = new Economy { Id = 1, FixedExpense = "Rent", FixedExpenseCost = 1000, Date = new DateTime(2000, 9, 12), userId = admin.Id };
        var economy2 = new Economy { Id = 2, FixedExpense = "Car payment", FixedExpenseCost = 250, Date = new DateTime(2001, 9, 12), userId = admin.Id, };
        var economy3 = new Economy { Id = 3, FixedExpense = "Utilities", FixedExpenseCost = 100, Date = new DateTime(2002, 9, 12) , userId = admin.Id };
        
        var economy4 = new Economy { Id = 4, FixedExpense = "Rent", FixedExpenseCost = 1000, Date = new DateTime(2003, 9, 12) , userId = admin2.Id };
        var economy5 = new Economy { Id = 5, FixedExpense = "Car payment", FixedExpenseCost = 250, Date = new DateTime(2004, 9, 12) , userId = admin2.Id };
        var economy6 = new Economy { Id = 6, FixedExpense = "Utilities", FixedExpenseCost = 100, Date = new DateTime(2005, 9, 12), userId = admin2.Id };
        db.Economies.AddRange(economy1, economy2, economy3, economy4, economy5, economy6);
        
        
        
        
        
        db.SaveChanges();
    }
}