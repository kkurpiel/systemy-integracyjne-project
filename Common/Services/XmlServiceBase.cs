using Common.Utils;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Common.Services
{
    public abstract class XmlServiceBase
    {
        protected string ImportDirectory => AppParams.ImportDirectory;

        /// <summary>
        /// Pobiera listę plików XML z katalogu importu
        /// </summary>
        public virtual List<string> GetFiles()
        {
            if (!Directory.Exists(ImportDirectory))
                Directory.CreateDirectory(ImportDirectory);

            return Directory.GetFiles(ImportDirectory, "*.xml").ToList();
        }

        /// <summary>
        /// Przenosi plik do podanego podkatalogu
        /// </summary>
        public virtual void MoveFile(string file, string catalog)
        {
            string targetDir = Path.Combine(ImportDirectory, catalog);
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            File.Move(file, Path.Combine(targetDir, Path.GetFileName(file)));
        }

        /// <summary>
        /// Pobiera typ pliku XML - zostanie nadpisany w projekcie pochodnym
        /// </summary>
        public abstract Type GetObjectType(string filePath);

        /// <summary>
        /// Deserializacja pliku XML do obiektu
        /// </summary>
        public virtual dynamic DeserializeXml(string filePath, Type type)
        {
            XmlSerializer serializer = new XmlSerializer(type);

            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                object? obj = serializer.Deserialize(stream);
                if (obj == null)
                    throw new InvalidOperationException($"Nie udało się zdeserializować pliku {filePath}");

                return obj;
            }
        }

        /// <summary>
        /// Walidacja pliku XML przez XSD
        /// </summary>
        public virtual void ValidateXmlByXsd(string filePath, string xsdFileName)
        {
            string xsdFile = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, xsdFileName);
            if (!File.Exists(xsdFile))
                throw new FileNotFoundException("Plik XSD nie został znaleziony.", xsdFile);

            XmlReaderSettings settings = new XmlReaderSettings
            {
                Schemas = new XmlSchemaSet(),
                ValidationType = ValidationType.Schema
            };
            settings.Schemas.Add("", xsdFile);

            settings.ValidationEventHandler += (sender, ex) =>
            {
                throw new Exception($"Dokument nie przeszedł walidacji schematem XSD: {ex.Message}");
            };

            using (XmlReader reader = XmlReader.Create(filePath, settings))
                while (reader.Read()) { }
        }
    }
}
