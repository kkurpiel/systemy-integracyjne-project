using Common.Models;
using NLog;
using WMS.Models;

namespace WMS.Services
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

                        if (fileType == typeof(XmlSupply))
                        {
                            xmlService.ValidateXmlByXsd(filePath, "supply.xsd");
                            XmlSupply supply = xmlService.DeserializeXml(filePath, fileType);
                            foreach (XmlSupplyItem item in supply.Items)
                            {
                                await mqService.PublishProductQuantityAsync(new ProductQuantity
                                { 
                                    Sku = item.Sku,
                                    Quantity = item.Quantity,
                                });
                            }
                        }
                        else if (fileType == typeof(XmlReservation))
                        {
                            xmlService.ValidateXmlByXsd(filePath, "reservation.xsd");
                            XmlReservation reservation = xmlService.DeserializeXml(filePath, fileType);
                            await mqService.SendReservationAsync(new Reservation
                            {
                                Number = reservation.Number,
                                Sku = reservation.Sku,
                                Quantity = reservation.Quantity,
                                ReservedQuantity = reservation.ReservedQuantity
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
