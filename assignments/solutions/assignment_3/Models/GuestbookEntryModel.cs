using System.ComponentModel.DataAnnotations;


namespace assignment_3.Models;
    
public class GuestbookEntryModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    [MinLength(5)]
    [MaxLength(50)]
    public string Title { get; set; }

    [Required]
    [MinLength(20)]
    [MaxLength(200)]
    public string Message { get; set; }
}
