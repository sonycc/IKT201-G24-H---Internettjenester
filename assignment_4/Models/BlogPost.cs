using Microsoft.Build.Framework;

namespace assignment_4.Models;

public class BlogPost
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; }

    [Required]
    public string Summary { get; set; }

    [Required]
    public string Content { get; set; }

    public DateTime Timestamp { get; set; }

    //User id of the person who wrote the post
    public string UserId { get; set; }

    //Navigation property to the user who created the post
    //TODO: make private?
    public ApplicationUser User { get; set; }
    
}