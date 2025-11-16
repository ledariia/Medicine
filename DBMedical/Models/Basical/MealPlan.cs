using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBMedical.Models.Relations;

namespace DBMedical.Models.Basical
{
    public class MealPlan
    {
        [Key]
        public int MealPlanID { get; set; }

        [Required, MaxLength(50)]
        public string DietType { get; set; }

        public int CaloriesPerDay { get; set; }

        public int MealsPerDay { get; set; }

        [MaxLength(200)]
        public string? Notes { get; set; }

        // Навігаційна властивість
        public ICollection<Stay>? Stays { get; set; }
    }
}
