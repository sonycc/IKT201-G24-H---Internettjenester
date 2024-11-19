using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Models;

public class Economy
{
    public int Id { get; set; }
    
    [StringLength(30)]
    public string FixedExpense { get; set; }
    
    public int FixedExpenseCost { get; set; }
    
    public DateOnly Date { get; set; }
    
    public string userId { get; set; }
    public ScrumfinUser user { get; set; }
    
    
}