using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Models;

public class Saving
{
    public int Id { get; set; }
    
    [StringLength(30)]
    public string Expense { get; set; }
    
    public int CostOfExpense { get; set; }
    
    public string? userId { get; set; }
    public ScrumfinUser? user { get; set; }
    
    
    public ICollection<SavingsGoal> SavingsGoals { get; set; } = new List<SavingsGoal>();
}