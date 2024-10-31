using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Models;

public class Economy
{
    public int Id { get; set; }
    
    [StringLength(30)]
    public int Income { get; set; }
    
    public string FixedExpense { get; set; }
    
    public int FixedExpenseCost { get; set; }
}