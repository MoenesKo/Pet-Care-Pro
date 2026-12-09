namespace PetCarePro
{
    public class Settings
    {
        public decimal PricePerDay { get; set; }
        public int DefaultStayDays { get; set; }
        public string DefaultCareOptions { get; set; } = "";
        public decimal VatPercentage { get; set; }
    }
}
