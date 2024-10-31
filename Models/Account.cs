namespace scrumfin.Models;

public class Account
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public string Name { get; set; }
    
    public int Balance { get; set; }
    
    public string Currency { get; set; }

    public void RecalculateAccountBalance() { }
}