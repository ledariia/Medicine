using DBMedical.Models.Basical;
using DBMedical.Models.Medical;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBMedical.Models.Relations
{
    public class Assignment
    {
        [Key]
        public int AssignmentID { get; set; }

        [ForeignKey(nameof(Guest))]
        public int GuestID { get; set; }
        public Guest Guest { get; set; }

        [ForeignKey(nameof(Procedure))]
        public int ProcedureID { get; set; }
        public Procedure Procedure { get; set; }

        [ForeignKey(nameof(Doctor))]
        public int DoctorID { get; set; }
        public Staff Doctor { get; set; }

        public DateTime Date { get; set; }

        [MaxLength(20)]
        public string? TimeSlot { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; } // Scheduled, Completed, Cancelled

        [MaxLength(200)]
        public string? Comments { get; set; }
    }
}