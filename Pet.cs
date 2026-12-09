namespace PetCarePro
{
    public class Pet
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string Name { get; set; } = "";
        public string Species { get; set; } = "";
        public string Breed { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public string ChipNumber { get; set; } = "";
        public string PhotoPath { get; set; } = "";
    }
}
