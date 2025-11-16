using DBMedical.Models.Basical;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBMedical.Models.Basical;

namespace DBMedical.Models.Medical
{
    public class LabTest
    {
        [Key]
        public int TestID { get; set; }

        [ForeignKey("Guest")]
        public int GuestID { get; set; }
        public Guest Guest { get; set; }

        [Required]
        [MaxLength(100)]
        public string TestType { get; set; }

        public DateTime DateTaken { get; set; }
        public DateTime? ResultDate { get; set; }

        [MaxLength(20)]
        public string Status { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorID { get; set; }
        public Staff Doctor { get; set; }

        public string ResultSummary { get; set; }
       
    }

}
