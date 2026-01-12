using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Isachi_Gavris_TicketingWeb.Models
{
    public class Equipment
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public int? DepartmentID { get; set; }
        public Department? Department { get; set; }

        [JsonIgnore]
        public ICollection<Ticket>? Tickets { get; set; }
    }
}