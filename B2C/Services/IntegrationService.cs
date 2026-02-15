using B2C.Models;
using Common.Models;
using NLog;

namespace B2C.Services
{
    internal class IntegrationService
    {
        private readonly MqService mqService;
        private readonly XmlService xmlService;
        private readonly Logger logger = LogManager.GetCurrentClassLogger();
        public IntegrationService()
        {
            xmlService = new XmlService();
            mqService = new MqService();
        }

        internal async Task Start()
        {
            await mqService.StartAsync();

            while (true)
            {
                await FilesImportAsync();
                await Task.Delay(3000);
            }
        }

        private async Task FilesImportAsync()
        {
            try
            {
                List<string> xmlFiles = xmlService.GetFiles();
                if (!xmlFiles.Any())
                    return;

                logger.Info($"Znaleziono pliki XML: {xmlFiles.Count}");
                foreach (string filePath in xmlFiles)
                {
                    try
                    {
                        logger.Info($"Przetwarzanie pliku: {filePath}");

                        Type fileType = xmlService.GetObjectType(filePath);

                        if (fileType == typeof(XmlOrder))
                        {
                            xmlService.ValidateXmlByXsd(filePath, "order.xsd");
                            XmlOrder order = xmlService.DeserializeXml(filePath, fileType);
                            await mqService.RequestOrderAsync(new NewOrderRequest
                            {
                                Number = order.Number,
                                Sku = order.Sku,
                                Quantity = order.Quantity,
                            });
                        }
                        else
                        {
                            throw new Exception("Nieobsługiwany typ pliku XML.");
                        }

                        xmlService.MoveFile(filePath, "Imported");
                    }
                    catch (Exception ex)
                    {
                        logger.Error($"Błąd przetwarzania pliku {filePath}: {ex}");
                        xmlService.MoveFile(filePath, "Error");
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Podczas pobierania plików xml wystąpił błąd:\n{ex}");
            }
        }
    }
}
