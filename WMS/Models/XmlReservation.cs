using System.Xml.Serialization;

namespace WMS.Models
{
    [XmlRoot("Reservation")]
    public class XmlReservation
    {
        [XmlElement("Number")]
        public string Number { get; set; } = string.Empty;
        [XmlElement("Sku")]
        public string Sku { get; set; } = string.Empty;
        [XmlElement("Quantity")]
        public decimal Quantity { get; set; }
        [XmlElement("Reserved-Quantity")]
        public decimal ReservedQuantity { get; set; }
    }
}
