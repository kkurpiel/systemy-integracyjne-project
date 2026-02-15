using B2C.Services;
using B2C.Utils;

internal class Program
{
    private static async Task Main(string[] args)
    {
        bool paramsInitialized = Init.InitParams();

        if (paramsInitialized)
        {
            IntegrationService integrationService = new IntegrationService();
            await integrationService.Start();
        }
    }
}