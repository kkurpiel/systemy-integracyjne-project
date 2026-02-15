namespace Common.Models
{
    public class ProductQuantity
    {
        public string Sku { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.Now;
    }
}
