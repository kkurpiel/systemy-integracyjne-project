using B2C.Models;
using Common.Services;
using System.Xml;

namespace B2C.Services
{
    internal class XmlService : XmlServiceBase
    {
        public override Type GetObjectType(string filePath)
        {
            using (var reader = XmlReader.Create(filePath))
            {
                reader.MoveToContent();
                if (reader.Name == "Order")
                    return typeof(XmlOrder);
                else
                    throw new Exception($"Nieobsługiwany typ pliku XML: {reader.Name}");
            }
        }
    }
}
