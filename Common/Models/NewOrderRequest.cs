namespace Common.Models
{
    public class NewOrderRequest
    {
        public string Number { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.Now;
    }
}
