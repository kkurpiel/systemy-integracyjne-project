using Common.Utils;
using Microsoft.Extensions.Configuration;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B2C.Utils
{
    internal static class Init
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        internal static bool InitParams()
        {
            try
            {
                IConfigurationRoot? configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

                AppParams.RabbitMqHost = configuration["RabbitMq:Host"] ?? string.Empty;
                AppParams.RabbitMqUser = configuration["RabbitMq:Username"] ?? string.Empty;
                AppParams.RabbitMqPassword = configuration["RabbitMq:Password"] ?? string.Empty;
                AppParams.ImportDirectory = configuration["ImportDirectory:Directory"] ?? string.Empty;


                if (string.IsNullOrEmpty(AppParams.RabbitMqHost) ||
                    string.IsNullOrEmpty(AppParams.RabbitMqUser) ||
                    string.IsNullOrEmpty(AppParams.RabbitMqPassword) ||
                    string.IsNullOrEmpty(AppParams.ImportDirectory))
                {
                    logger.Error("Błędne parametry połączenia z RabbitMQ lub ścieżki importu dokumentów w pliku appsettings.json");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Błąd podczas inicjalizacji parametrów aplikacji");
                return false;
            }
        }
    }
}
