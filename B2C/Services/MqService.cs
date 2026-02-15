using Common.Models;
using Common.Utils;
using MassTransit;
using NLog;

namespace B2C.Services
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

                cfg.ReceiveEndpoint("b2c_product_quantity", e =>
                {
                    e.Handler<ProductQuantity>(context =>
                    {
                        logger.Info($"[B2C] Odebrano stan produktu: {context.Message.Sku} (ilość: {context.Message.Quantity})");
                        return Task.CompletedTask;
                    });
                });
                cfg.ReceiveEndpoint("reservation", e =>
                {
                    e.Handler<Reservation>(context =>
                    {
                        logger.Info($"[B2C] Odebrano rezerwację towaru {context.Message.Sku} dla zamówienia {context.Message.Number} (ilość: {context.Message.ReservedQuantity}/{context.Message.Quantity})");
                        return Task.CompletedTask;
                    });
                });
            });
        }
        internal async Task StartAsync() => await this.bus.StartAsync();
        internal async Task StopAsync() => await this.bus.StopAsync();

        internal async Task RequestOrderAsync(NewOrderRequest request)
        {
            IRequestClient<NewOrderRequest> client = this.bus.CreateRequestClient<NewOrderRequest>(new Uri($"rabbitmq://{AppParams.RabbitMqHost}/new_order"));
            Response<NewOrderResponse>? response = await client.GetResponse<NewOrderResponse>(request);
            logger.Info($"[B2C] Wysłano wiadomość o zamówieniu {request.Number} na produkt: {request.Sku} (ilość: {request.Quantity})");

            if (response != null)
                logger.Info($"[B2C] Odebrano potwierdzenie dostarczenia: {response.Message.IsAccepted}");
        }
    }
}
