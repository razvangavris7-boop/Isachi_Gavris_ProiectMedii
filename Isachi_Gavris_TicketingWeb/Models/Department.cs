using System.ComponentModel.DataAnnotations;

namespace Isachi_Gavris_TicketingWeb.Models
{
    public class Department
    {
        public int ID { get; set; }

        [Display(Name = "Department Name")]
        public string Name { get; set; }

        public ICollection<Equipment>? Equipments { get; set; }
    }
}