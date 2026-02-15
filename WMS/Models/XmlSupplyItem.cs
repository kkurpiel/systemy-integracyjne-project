using System.Xml.Serialization;

namespace WMS.Models
{
    public class XmlSupplyItem
    {
        [XmlElement("Supply-Lp")]
        public int Lp { get; set; }
        [XmlElement("SKU")]
        public string Sku { get; set; } = string.Empty;
        [XmlElement("Quantity")]
        public int Quantity { get; set; }
    }
}
