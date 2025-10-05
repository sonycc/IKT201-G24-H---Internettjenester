using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace scrumfin.Models
{
    public class CreateGoalViewModel
    {
        public SavingsGoal Goal { get; set; } = new SavingsGoal();
        public SelectList SavingsList { get; set; }
    }
}
