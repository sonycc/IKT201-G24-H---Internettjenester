using System;
using System.ComponentModel.DataAnnotations;

namespace scrumfin.Models
{
    public class SavingsGoal
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string GoalType { get; set; } // e.g., Buffer, Reise, etc.

        [Required]
        [DataType(DataType.Currency)]
        public decimal TargetAmount { get; set; } // Målsum

        [Required]
        [DataType(DataType.Date)]
        public DateTime TargetDate { get; set; } // Måldato

        [Required]
        public string Account { get; set; } // Konto (choose account)

        public int SavingId { get; set; } // Link to a saving
        public Saving Saving { get; set; } // Navigation property to link to Saving
    }
}