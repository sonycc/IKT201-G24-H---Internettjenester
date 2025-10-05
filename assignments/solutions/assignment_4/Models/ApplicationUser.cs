namespace assignment_4.Models;

using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;


public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(20, MinimumLength = 5)]
    public string Nickname { get; set; }
    
}