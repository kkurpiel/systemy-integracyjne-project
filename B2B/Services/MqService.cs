using Common.Models;
using Common.Utils;
using MassTransit;
using NLog;

namespace B2B.Services
{
    internal class MqService
    {
        private readonly IBusControl bus;
        private readonly Logger logger = LogManager.GetCurrentClassLogger();
        internal MqService()
        {

            this.bus = Bus.Factory.CreateUsingRabbitMq(cfg =>
            {
                cfg.Host(AppParams.RabbitMqHost, "/", h =>
                {
                    h.Username(AppParams.RabbitMqUser);
                    h.Password(AppParams.RabbitMqPassword);
                });

                cfg.ReceiveEndpoint("b2b_product_quantity", e =>
                {
                    e.Handler<ProductQuantity>(context =>
                    {
                        logger.Info($"[B2B] Odebrano stan produktu: {context.Message.Sku} (ilość: {context.Message.Quantity})");
                        return Task.CompletedTask;
                    });
                });
            });
        }
        internal async Task StartAsync() => await this.bus.StartAsync();
        internal async Task StopAsync() => await this.bus.StopAsync();
    }
}
