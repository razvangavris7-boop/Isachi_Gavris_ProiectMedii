namespace Isachi_Gavris_TicketingMobile.Models
{
    public class Ticket
    {
        public int ID { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }

        // Chei straine (pentru a sti ce ID sa trimitem la server)
        public int? CategoryID { get; set; }
        public int? TechnicianID { get; set; }
        public int? EquipmentID { get; set; }

        // Obiecte de navigare (pentru a afisa Numele in loc de ID in lista)
        public Category Category { get; set; }
        public Technician Technician { get; set; }
    }
}