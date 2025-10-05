using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using scrumfin.Models;

namespace scrumfin.Data;

public class ApplicationDbContext : IdentityDbContext<ScrumfinUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Models.Saving> Savings { get; set; }
    public DbSet<Models.Economy> Economies { get; set; }
    public DbSet<Models.SavingsGoal> SavingsGoals { get; set; }
    
    public DbSet<Models.IncomeType> IncomeTypes { get; set; }
    
}
