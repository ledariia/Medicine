using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBMedical.Models.Junctions;

namespace DBMedical.Models.Medical
{
    public class TreatmentProgram
    {
        [Key]
        public int ProgramID { get; set; }

        [Required]
        [MaxLength(100)]
        public string ProgramName { get; set; }

        public string Description { get; set; }

        public int DurationDays { get; set; }

        // 🔹 Зв’язки
        public ICollection<ProgramProcedure> ProgramProcedures { get; set; }
    }
}
