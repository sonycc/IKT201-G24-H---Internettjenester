using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using scrumfin.Models;

namespace scrumfin.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Saving> Savings { get; set; }
        public DbSet<SavingsGoal> SavingsGoals { get; set; } // Add this line
    }
}