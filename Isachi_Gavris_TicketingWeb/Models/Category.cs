using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; 

namespace Isachi_Gavris_TicketingWeb.Models
{
    public class Category
    {
        public int ID { get; set; }
        public string Name { get; set; }

      
        [JsonIgnore]
        public ICollection<Ticket>? Tickets { get; set; }
    }
}