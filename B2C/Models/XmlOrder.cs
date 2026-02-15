using System.Xml.Serialization;

namespace B2C.Models
{
    [XmlRoot("Order")]
    public class XmlOrder
    {
        [XmlElement("Number")]
        public string Number { get; set; } = string.Empty;
        [XmlElement("SKU")]
        public string Sku { get; set; } = string.Empty;
        [XmlElement("Quantity")]
        public int Quantity { get; set; }
    }
}
