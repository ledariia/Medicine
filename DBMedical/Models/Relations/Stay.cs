using DBMedical.Models.Basical;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBMedical.Models.Medical;

namespace DBMedical.Models.Relations
{
    public class Stay
    {
        [Key]
        public int StayID { get; set; }

        [ForeignKey(nameof(Guest))]
        public int GuestID { get; set; }
        public Guest Guest { get; set; }

        [ForeignKey(nameof(Room))]
        public int RoomID { get; set; }
        public Room Room { get; set; }

        [ForeignKey(nameof(MealPlan))]
        public int? MealPlanID { get; set; }
        public MealPlan MealPlan { get; set; }

        [ForeignKey(nameof(Doctor))]
        public int DoctorID { get; set; }
        public Staff Doctor { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public DateTime? ActualCheckOut { get; set; }

        [MaxLength(20)]
        public string? PaymentStatus { get; set; } // Paid, Pending, Cancelled
    }
}
