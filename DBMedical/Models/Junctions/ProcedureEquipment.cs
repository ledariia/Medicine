using DBMedical.Models.Basical;
using DBMedical.Models.Medical;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBMedical.Models.Junctions
{
    public class ProcedureEquipment
    {
        
        public int ProcedureID { get; set; }
        public Procedure Procedure { get; set; }
        public int EquipmentID { get; set; }
        public Equipment Equipment { get; set; }
    }
}
