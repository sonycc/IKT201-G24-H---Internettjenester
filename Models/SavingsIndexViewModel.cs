using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace scrumfin.Models
{
    public class SavingsIndexViewModel
    {
        public IEnumerable<Saving> Savings { get; set; } // Liste over spareavtaler
        public IEnumerable<SavingsGoal> SavingsGoals { get; set; } // Liste over sparemål

        // Felt for å opprette et nytt sparemål
        [Required]
        public string GoalType { get; set; } // Måltype (Buffer, Reise, osv.)

        [Required]
        [DataType(DataType.Currency)]
        public decimal TargetAmount { get; set; } // Målsum

        [Required]
        [DataType(DataType.Date)]
        public DateTime TargetDate { get; set; } // Måldato

        [Required]
        public string Account { get; set; } // Konto

        [Required]
        public int SavingId { get; set; } // Kobling til en eksisterende spareavtale
    }
}