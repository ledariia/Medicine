using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using DBMedical.Models.Medical;
using DBMedical.Models.Relations;

namespace DBMedical.Models.Basical
{
    public class Staff
    {
        [Key]
        public int StaffID { get; set; }

        [Required, MaxLength(50)]
        public string LastName { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; }

        [Required, MaxLength(50)]
        public string Position { get; set; } // лікар, адміністратор, медсестра

        [MaxLength(50)]
        public string? Department { get; set; }

        [MaxLength(100)]
        public string? Schedule { get; set; }

        [MaxLength(100)]
        public string? Qualification { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; } // Active, On Leave тощо

        // Навігаційні властивості
        public ICollection<Stay>? Stays { get; set; }
        public ICollection<Assignment>? Assignments { get; set; }
        public ICollection<LabTest>? LabTests { get; set; }
        public ICollection<Incident>? Incidents { get; set; }
    }
}
