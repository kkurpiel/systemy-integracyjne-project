using Common.Services;
using System.Xml;
using WMS.Models;

namespace WMS.Services
{
    internal class XmlService : XmlServiceBase
    {
        public override Type GetObjectType(string filePath)
        {
            using (var reader = XmlReader.Create(filePath))
            {
                reader.MoveToContent();
                if (reader.Name == "Supply")
                    return typeof(XmlSupply);
                else if (reader.Name == "Reservation")
                    return typeof(XmlReservation);
                else
                    throw new Exception($"Nieobsługiwany typ pliku XML: {reader.Name}");
            }
        }
    }
}
