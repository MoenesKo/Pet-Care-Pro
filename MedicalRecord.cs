namespace PetCarePro
{
    public class MedicalRecord
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string Vaccinations { get; set; } = "";
        public string Medication { get; set; } = "";
        public string Allergies { get; set; } = "";
        public string Notes { get; set; } = "";
    }
}
