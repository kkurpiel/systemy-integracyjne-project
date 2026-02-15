using Common.Models;
using Common.Utils;
using MassTransit;
using NLog;

namespace WMS.Services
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

                cfg.ReceiveEndpoint("new_order", e =>
                {
                    e.Handler<NewOrderRequest>(async context =>
                    {
                        var req = context.Message;

                        logger.Info($"[WMS] Odebrano zamówienie {req.Number} na {req.Sku} (ilość: {req.Quantity})");

                        bool accepted = true;

                        await context.RespondAsync(new NewOrderResponse
                        {
                            Number = req.Number,
                            Sku = req.Sku,
                            IsAccepted = accepted
                        });

                        logger.Info($"[WMS] Odesłano odpowiedź dla {req.Number}: IsAccepted={accepted}");
                    });
                });
            });
        }

        internal async Task StartAsync() => await this.bus.StartAsync();
        internal async Task StopAsync() => await this.bus.StopAsync();

        internal async Task PublishProductQuantityAsync(ProductQuantity quantity)
        {
            await this.bus.Publish(quantity);

            logger.Info($"[WMS] Opublikowano stan magazynowy: {quantity.Sku} (ilość: {quantity.Quantity})");
        }

        internal async Task SendReservationAsync(Reservation reservation)
        {
            ISendEndpoint endpoint = await this.bus.GetSendEndpoint(new Uri($"rabbitmq://{AppParams.RabbitMqHost}/reservation"));
            await endpoint.Send(reservation);
            logger.Info($"[WMS] Wysłano rezerwację towaru {reservation.Sku} dla zamówienia {reservation.Number} (ilość: {reservation.ReservedQuantity}/{reservation.Quantity})");
        }
    }
}
