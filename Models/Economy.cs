using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Models;

public class Economy
{
    public int Id { get; set; }
    
    [StringLength(30)]
    public string FixedExpense { get; set; }
    
    public int FixedExpenseCost { get; set; }
    
    //FK til savings
    public ICollection<Saving> Savings { get; set; } 
    
    //Fra User
    public string UserIncome { get; set; }
}