using DBMedical.Models.Basical;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBMedical.Models.Relations
{
    public class Incident
    {
        [Key]
        public int IncidentID { get; set; }

        public DateTime Date { get; set; }

        [Required, MaxLength(200)]
        public string Description { get; set; }

        [MaxLength(50)]
        public string? Type { get; set; } // Medical, Technical, Complaint

        [ForeignKey(nameof(Staff))]
        public int StaffID { get; set; }
        public Staff Staff { get; set; }

        public bool Resolved { get; set; }

        [MaxLength(200)]
        public string? Comment { get; set; }
    }
}
