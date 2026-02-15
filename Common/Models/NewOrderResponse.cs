namespace Common.Models
{
    public class NewOrderResponse
    {
        public string Number { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public bool IsAccepted { get; set; }
    }
}
