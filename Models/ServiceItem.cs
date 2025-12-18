namespace Root_Estimate.Models
{
    public class ServiceItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quanity { get; set; } = 1;
        public decimal Cost { get; set; } = 0.00M;

        public int QuoteId { get; set; }

        public Quote Quote { get; set; }
    }
}
