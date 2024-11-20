namespace scrumfin.Models;

public class IncomeType
{
    public int Id { get; set; }
    
    public string IncomeName { get; set; }
    
    public float Amount { get; set; }
    
    public DateOnly Date { get; set; }
    
    public string? userId { get; set; }
    public ScrumfinUser? user { get; set; }
}