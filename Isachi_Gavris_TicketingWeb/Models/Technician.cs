using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Isachi_Gavris_TicketingWeb.Models
{
    public class Technician
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string FullName => FirstName + " " + LastName;

        [JsonIgnore]
        public ICollection<Ticket>? Tickets { get; set; }
    }
}