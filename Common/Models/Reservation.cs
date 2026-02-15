namespace Common.Models
{
    public class Reservation
    {
        public string Number { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal ReservedQuantity { get; set; }
    }
}
