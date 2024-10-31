namespace scrumfin.Models;

public class Transaction
{
    public int TransactionId { get; set; }
    
    public int AccountId { get; set; }
    
    public int value { get; set; }
    
    public string Currency { get; set; }
    
    public DateTime Date { get; set; }
}