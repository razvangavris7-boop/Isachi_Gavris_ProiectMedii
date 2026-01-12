namespace Isachi_Gavris_TicketingMobile.Models
{
    public class Technician
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }
}