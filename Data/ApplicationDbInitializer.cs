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
        
        var admin = new ScrumfinUser { UserName = "admin@uia.no", Email = "admin@uia.no", EmailConfirmed = true, Nickname = "Fer" };
        um.CreateAsync(admin, "Password1.").Wait();
        var admin2 = new ScrumfinUser { UserName = "fer@uia.no", Email = "fer@uia.no", EmailConfirmed = true, Nickname = "FerTheBear" };
        um.CreateAsync(admin2, "Password1.").Wait();

        var income1 = new IncomeType { Id = 1, IncomeName = "Work", Amount = 10000, Date = new DateOnly(1998, 10, 14), userId = admin.Id };
        var income2 = new IncomeType { Id = 2, IncomeName = "Freelancing", Amount = 2500, Date = new DateOnly(2005, 5, 20), userId = admin.Id };
        var income3 = new IncomeType { Id = 3, IncomeName = "Investments", Amount = 7500, Date = new DateOnly(2010, 3, 15), userId = admin.Id };
        
        var income4 = new IncomeType { Id = 4, IncomeName = "Rent", Amount = 1200, Date = new DateOnly(2020, 1, 10), userId = admin2.Id };
        var income5 = new IncomeType { Id = 5, IncomeName = "Side Business", Amount = 4000, Date = new DateOnly(2021, 6, 25), userId = admin2.Id };
        var income6 = new IncomeType { Id = 6, IncomeName = "Bonus", Amount = 3000, Date = new DateOnly(2023, 11, 20), userId = admin2.Id };
        db.IncomeTypes.AddRange(income1, income2, income3, income4, income5, income6, income6);
        
        var saving1 = new Saving { Id = 1, Expense = "Groceries", CostOfExpense = 150, userId = admin.Id };
        var saving2 = new Saving { Id = 2, Expense = "Car Maintenance", CostOfExpense = 300, userId = admin.Id };
        var saving3 = new Saving { Id = 3, Expense = "Utilities", CostOfExpense = 100, userId = admin.Id };
        
        var saving4 = new Saving { Id = 4, Expense = "Groceries", CostOfExpense = 150, userId = admin2.Id };
        var saving5 = new Saving { Id = 5, Expense = "Car Maintenance", CostOfExpense = 300, userId = admin2.Id };
        var saving6 = new Saving { Id = 6, Expense = "Utilities", CostOfExpense = 100, userId = admin2.Id };
        db.Savings.AddRange(saving1, saving2, saving3, saving4, saving5, saving6);
        
        var savingsGoal1 = new SavingsGoal { Id = 1, GoalType = "Buffer", TargetAmount = 5000m, TargetDate = new DateTime(2025, 6, 1), SavingId = 1, Saving = saving1 };
        var savingsGoal2 = new SavingsGoal { Id = 2, GoalType = "Reise", TargetAmount = 3000m, TargetDate = new DateTime(2024, 12, 31), Saving = saving2 };
        var savingsGoal3 = new SavingsGoal { Id = 3, GoalType = "Emergency Fund", TargetAmount = 10000m, TargetDate = new DateTime(2025, 1, 1), Saving = saving3 };
        var savingsGoal4 = new SavingsGoal { Id = 4, GoalType = "Car Upgrade", TargetAmount = 7000m, TargetDate = new DateTime(2025, 7, 1), Saving = saving4 };
        var savingsGoal5 = new SavingsGoal { Id = 5, GoalType = "Home Improvement", TargetAmount = 15000m, TargetDate = new DateTime(2026, 1, 1), Saving = saving5 };
        var savingsGoal6 = new SavingsGoal { Id = 6, GoalType = "Investments", TargetAmount = 17000m, TargetDate = new DateTime(2027, 1, 1), Saving = saving6 };
        db.SavingsGoals.AddRange(savingsGoal1, savingsGoal2, savingsGoal3, savingsGoal4, savingsGoal5, savingsGoal6);
        
        var economy1 = new Economy { Id = 1, FixedExpense = "Rent", FixedExpenseCost = 1000, Date = new DateOnly(2000, 9, 12), userId = admin.Id };
        var economy2 = new Economy { Id = 2, FixedExpense = "Car payment", FixedExpenseCost = 250, Date = new DateOnly(2001, 9, 12), userId = admin.Id, };
        var economy3 = new Economy { Id = 3, FixedExpense = "Utilities", FixedExpenseCost = 100, Date = new DateOnly(2002, 9, 12) , userId = admin.Id };
        
        var economy4 = new Economy { Id = 4, FixedExpense = "Rent", FixedExpenseCost = 1000, Date = new DateOnly(2003, 9, 12) , userId = admin2.Id };
        var economy5 = new Economy { Id = 5, FixedExpense = "Car payment", FixedExpenseCost = 250, Date = new DateOnly(2004, 9, 12) , userId = admin2.Id };
        var economy6 = new Economy { Id = 6, FixedExpense = "Utilities", FixedExpenseCost = 100, Date = new DateOnly(2005, 9, 12), userId = admin2.Id };
        db.Economies.AddRange(economy1, economy2, economy3, economy4, economy5, economy6);
        
        
        
        
        
        db.SaveChanges();
    }
}