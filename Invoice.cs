using System;

namespace PetCarePro
{
    public class Invoice
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int StayId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal VatPercentage { get; set; }
    }
}
