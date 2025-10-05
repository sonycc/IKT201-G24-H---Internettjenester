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

        var incomeList = new List<IncomeType>
        {
            new IncomeType { Id = 1, IncomeName = "Work", Amount = 10000, Date = new DateOnly(2024, 10, 1), userId = admin.Id },
            new IncomeType { Id = 2, IncomeName = "Freelancing", Amount = 2500, Date = new DateOnly(2024, 10, 15), userId = admin.Id },
            new IncomeType { Id = 3, IncomeName = "Investments", Amount = 7500, Date = new DateOnly(2024, 11, 5), userId = admin.Id },
            new IncomeType { Id = 4, IncomeName = "Rent", Amount = 1200, Date = new DateOnly(2024, 11, 10), userId = admin2.Id },
            new IncomeType { Id = 5, IncomeName = "Side Business", Amount = 4000, Date = new DateOnly(2024, 12, 20), userId = admin2.Id },
            new IncomeType { Id = 6, IncomeName = "Bonus", Amount = 3000, Date = new DateOnly(2024, 12, 25), userId = admin2.Id }
        };

        for (int i = 7; i <= 20; i++)
        {
            incomeList.Add(new IncomeType { Id = i, IncomeName = $"Miscellaneous {i}", Amount = 1000 * i, Date = new DateOnly(2024, 10 + (i % 3), i % 28 + 1), userId = admin.Id });
        }

        db.IncomeTypes.AddRange(incomeList);

        var savingList = new List<Saving>
        {
            new Saving { Id = 1, Expense = "Groceries", CostOfExpense = 150, userId = admin.Id },
            new Saving { Id = 2, Expense = "Car Maintenance", CostOfExpense = 300, userId = admin.Id },
            new Saving { Id = 3, Expense = "Utilities", CostOfExpense = 100, userId = admin.Id },
            new Saving { Id = 4, Expense = "Groceries", CostOfExpense = 150, userId = admin2.Id },
            new Saving { Id = 5, Expense = "Car Maintenance", CostOfExpense = 300, userId = admin2.Id },
            new Saving { Id = 6, Expense = "Utilities", CostOfExpense = 100, userId = admin2.Id }
        };

        db.Savings.AddRange(savingList);

        var savingsGoalList = new List<SavingsGoal>
        {
            new SavingsGoal { Id = 1, GoalType = "Buffer", TargetAmount = 5000m, TargetDate = new DateTime(2024, 12, 31), SavingId = 1, Saving = savingList[0] },
            new SavingsGoal { Id = 2, GoalType = "Reise", TargetAmount = 3000m, TargetDate = new DateTime(2024, 12, 31), SavingId = 2, Saving = savingList[1] },
            new SavingsGoal { Id = 3, GoalType = "Emergency Fund", TargetAmount = 10000m, TargetDate = new DateTime(2024, 12, 15), SavingId = 3, Saving = savingList[2] },
            new SavingsGoal { Id = 4, GoalType = "Car Upgrade", TargetAmount = 7000m, TargetDate = new DateTime(2024, 12, 20), SavingId = 4, Saving = savingList[3] },
            new SavingsGoal { Id = 5, GoalType = "Home Improvement", TargetAmount = 15000m, TargetDate = new DateTime(2024, 11, 30), SavingId = 5, Saving = savingList[4] },
            new SavingsGoal { Id = 6, GoalType = "Investments", TargetAmount = 17000m, TargetDate = new DateTime(2024, 12, 25), SavingId = 6, Saving = savingList[5] }
        };

        db.SavingsGoals.AddRange(savingsGoalList);

        var economyList = new List<Economy>
        {
            new Economy { Id = 1, FixedExpense = "Rent", FixedExpenseCost = 1000, Date = new DateOnly(2024, 10, 5), userId = admin2.Id },
            new Economy { Id = 2, FixedExpense = "Car payment", FixedExpenseCost = 250, Date = new DateOnly(2024, 11, 10), userId = admin2.Id },
            new Economy { Id = 3, FixedExpense = "Utilities", FixedExpenseCost = 100, Date = new DateOnly(2024, 12, 15), userId = admin2.Id },
            new Economy { Id = 4, FixedExpense = "Rent", FixedExpenseCost = 1000, Date = new DateOnly(2024, 10, 20), userId = admin2.Id },
            new Economy { Id = 5, FixedExpense = "Car payment", FixedExpenseCost = 250, Date = new DateOnly(2024, 11, 25), userId = admin2.Id },
            new Economy { Id = 6, FixedExpense = "Utilities", FixedExpenseCost = 100, Date = new DateOnly(2024, 12, 5), userId = admin2.Id }
        };

        db.Economies.AddRange(economyList);

        db.SaveChanges();
    }
}
