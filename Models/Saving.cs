using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace scrumfin.Models;

public class Saving
{
    public int Id { get; set; }

    [StringLength(30)] public string Expense { get; set; } = string.Empty;
    
    public int CostOfExpense { get; set; } 

    [Required] [StringLength(30)] public string Name { get; set; } = string.Empty;

    [Required] [DataType(DataType.Currency)] public decimal Amount { get; set; } = 0.0m;
}