using System;

namespace PetCarePro
{
    public class Stay
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public int? EnclosureId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string Status { get; set; } = "";
    }
}
