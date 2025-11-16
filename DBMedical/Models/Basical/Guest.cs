using DBMedical.Models.Medical;
using DBMedical.Models.Relations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DBMedical.Models.Basical
{
    public class Guest
    {
        [Key]
        public int GuestID { get; set; }

        [Required, MaxLength(50)]
        public string LastName { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; }

        [MaxLength(50)]
        public string? MiddleName { get; set; }

        [Required, MaxLength(20)]
        public string PassportNumber { get; set; }

        [Required, MaxLength(15)]
        public string Phone { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [Column(TypeName = "date")]
        public DateTime DateOfBirth { get; set; }

        [MaxLength(200)]
        public string? FoodRestrictions { get; set; }

        [MaxLength(300)]
        public string? HealthNotes { get; set; }

        [MaxLength(50)]
        public string? InsuranceType { get; set; }

        public decimal? InsuranceLimit { get; set; }

        // Навігаційні властивості
        /* public ICollection<Stay>? Stays { get; set; }
         public ICollection<Assignment>? Assignments { get; set; }*/
        public ICollection<LabTest>? LabTests { get; set; }
        public ICollection<Stay>? Stays { get; set; }
        public ICollection<Assignment>? Assignments { get; set; }
    }
}

