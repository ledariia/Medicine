using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBMedical.Models.Junctions;

namespace DBMedical.Models.Basical
{
    public class Equipment
    {
        [Key]
        public int EquipmentID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string? Location { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } // Active, Broken, Maintenance

        [Column(TypeName = "date")]
        public DateTime? MaintenanceDate { get; set; }

        // Навігаційна властивість
        public ICollection<ProcedureEquipment>? ProcedureEquipments { get; set; }
    }
}
