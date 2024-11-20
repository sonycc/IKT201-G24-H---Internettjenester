using Microsoft.AspNetCore.Identity;

namespace scrumfin.Models;

public class ScrumfinUser : IdentityUser
{ 
    public string Nickname { get; set; }
    
    
    //FK til income
    public ICollection<IncomeType> IncomeTypes { get; set; } = new List<IncomeType>();
    //FK til economy
    public ICollection<Economy> Economies { get; set; } = new List<Economy>();
    
    //FK til savings
    public ICollection<Saving> Savings { get; set; } = new List<Saving>();
    
    public decimal Income => IncomeTypes?.Sum(e => (decimal)e.Amount) ?? 0;

    public decimal NetIncome => Income - (Economies?.Sum(e => e.FixedExpenseCost) ?? 0);
    
    public decimal SavedIncome => NetIncome - (Savings?.Sum(e => e.CostOfExpense) ?? 0);
    
}