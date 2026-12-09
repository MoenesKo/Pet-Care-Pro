using System.Collections.Generic;

namespace PetCarePro
{
    public class Klant
    {
        public int Id { get; set; }
        public string Naam { get; set; } = "";
        public string Adres { get; set; } = "";
        public string Telefoonnummer { get; set; } = "";
        public string Email { get; set; } = "";
        public string Opmerkingen { get; set; } = "";
        public List<Huisdier> Huisdieren { get; set; } = new List<Huisdier>();
    }
}
