using System.ComponentModel.DataAnnotations;

namespace Isachi_Gavris_TicketingWeb.Models
{
    public class Ticket
    {
        public int ID { get; set; }

        public string Description { get; set; }
        public string Status { get; set; }

        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }
        public int? CategoryID { get; set; }
        public Category? Category { get; set; }

        public int? TechnicianID { get; set; }
        public Technician? Technician { get; set; }

        public int? EquipmentID { get; set; }
        public Equipment? Equipment { get; set; }
    }
}