using Microsoft.AspNetCore.Identity;

namespace scrumfin.Models;

public class ScrumfinUser : IdentityUser
{ 
    public string Nickname { get; set; }
    
    public int Income { get; set; }
    
    
    //FK til economy
    public ICollection<Economy> Economies { get; set; } 
}