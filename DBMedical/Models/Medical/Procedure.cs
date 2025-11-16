using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBMedical.Models.Relations;
using DBMedical.Models.Junctions;


namespace DBMedical.Models.Medical
{
    public class Procedure
    {
        [Key]
        public int ProcedureID { get; set; }

        [Required]
        [MaxLength(100)]
        public string ProcedureName { get; set; }

        [MaxLength(50)]
        public string TemperatureRange { get; set; }

        public int DurationMinutes { get; set; }

        public string Contraindications { get; set; }

        public bool EquipmentRequired { get; set; }

        [MaxLength(50)]
        public string ProcedureType { get; set; }

        // 🔹 Зв’язки
        public ICollection<Assignment> Assignments { get; set; }
        public ICollection<ProgramProcedure> ProgramProcedures { get; set; }
        public ICollection<ProcedureEquipment> ProcedureEquipments { get; set; }
    }
}
