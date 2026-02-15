using System.Xml.Serialization;
using WMS.Utils;

namespace WMS.Models
{
    [XmlRoot("Supply")]
    public class XmlSupply
    {
        [XmlElement("Number")]
        public string Number { get; set; } = string.Empty;
        [XmlElement("Document-Date", DataType = "date")]
        public DateTime DocumentDate { get; set; }
        [XmlElement("Supply-Status")]
        public SupplyStatus Status { get; set; }
        [XmlArray("Items")]
        [XmlArrayItem("Item")]
        public List<XmlSupplyItem> Items { get; set; } = new List<XmlSupplyItem>();
    }
}
