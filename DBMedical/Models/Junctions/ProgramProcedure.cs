using DBMedical.Models.Medical;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBMedical.Models.Junctions
{
    public class ProgramProcedure
    {
        
        public int ProgramID { get; set; }
        public TreatmentProgram TreatmentProgram { get; set; }
        public int ProcedureID { get; set; }
        public Procedure Procedure { get; set; }
    }
}
