namespace assignment_4.Models;

using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;


public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string Nickname { get; set; }
    
}