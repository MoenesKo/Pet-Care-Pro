namespace PetCarePro
{
    public class Huisdier
    {
        public int Id { get; set; }
        public Klant Eigenaar { get; set; }
        public string Naam { get; set; } = "";
        public string Soort { get; set; } = "";
        public string Ras { get; set; } = "";
        public int Leeftijd { get; set; }
        public string Geslacht { get; set; } = "";
        public string Chipnummer { get; set; } = "";
        public string FotoPad { get; set; } = "";

        public Huisdier(Klant eigenaar)
        {
            Eigenaar = eigenaar;
            eigenaar.Huisdieren.Add(this);
        }
    }
}
