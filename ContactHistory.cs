using System;

namespace PetCarePro
{
    public class ContactHistory
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime ContactDate { get; set; }
        public string Method { get; set; } = "";
        public string Notes { get; set; } = "";
    }
}
