using System.Xml.Serialization;

namespace WMS.Utils
{
    public enum SupplyStatus
    {
        [XmlEnum("Buffer")]
        Buffer,
        [XmlEnum("Confirmed")]
        Confirmed
    }
}
