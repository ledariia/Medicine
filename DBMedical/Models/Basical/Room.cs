using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBMedical.Models.Relations;

namespace DBMedical.Models.Basical
{
    public class Room
    {
        [Key]
        public int RoomID { get; set; }

        [Required, MaxLength(10)]
        public string Building { get; set; }

        [Required]
        public string RoomNumber { get; set; }

        [Required, MaxLength(30)]
        public string RoomType { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } // наприклад: "Available", "Occupied"

        public int Capacity { get; set; }

        [MaxLength(100)]
        public string? CurrentCondition { get; set; }

        // Навігаційна властивість
        public ICollection<Stay>? Stays { get; set; }
    }
}
