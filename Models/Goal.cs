namespace scrumfin.Models;

public class Goal
{
    public int Id { get; set; }
    
    public string Name { get; set; }
    
    public int Score { get; set; }
    
    public int Points { get; set; }
    
    public int AccountId { get; set; }
    
    public void CheckGoal() { }
    
}