using B2B.Services;
using B2B.Utils;

internal class Program
{
    private static async Task Main(string[] args)
    {
        bool paramsInitialized = Init.InitParams();

        if (paramsInitialized)
        {
            MqService mqService = new MqService();
            await mqService.StartAsync();

            while (true) {}
        }
    }
}